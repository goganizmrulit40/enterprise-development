using AutoService.Contracts.Dtos;
using AutoService.Contracts.Grpc.Generator;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Interfaces;
using Grpc.Core;

namespace AutoService.Api.Services;

/// <summary>
/// Фоновый сервис импорта сгенерированных контрактов:
/// вычитывает поток из сервиса генерации и сохраняет сущности через сервисный слой.
/// </summary>
public class GeneratedDataImportService(
    GeneratorService.GeneratorServiceClient generatorClient,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratedDataImportService> logger) : BackgroundService
{
    private static readonly TimeSpan _startupDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Дождаться готовности зависимостей и импортировать сгенерированные данные.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(_startupDelay, stoppingToken);

        await ImportWithRetry(EntityKind.Client, 10, stoppingToken);
        await ImportWithRetry(EntityKind.Mechanic, 5, stoppingToken);
        await ImportWithRetry(EntityKind.WorkType, 5, stoppingToken);
        await ImportWithRetry(EntityKind.Car, 15, stoppingToken);
        await ImportWithRetry(EntityKind.Order, 20, stoppingToken);

        logger.LogInformation("Импорт сгенерированных данных завершён");
    }

    private async Task ImportWithRetry(EntityKind kind, int count, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await Import(kind, count, cancellationToken);
                return;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Не удалось получить данные от генератора, повтор через {Delay}", _retryDelay);
                await Task.Delay(_retryDelay, cancellationToken);
            }
        }
    }

    private async Task Import(EntityKind kind, int count, CancellationToken cancellationToken)
    {
        logger.LogInformation("Запрос генерации {Count} сущностей вида {Kind}", count, kind);

        using var call = generatorClient.Generate(
            new GenerateRequest { Kind = kind, Count = count },
            cancellationToken: cancellationToken);

        var imported = 0;
        await foreach (var entity in call.ResponseStream.ReadAllAsync(cancellationToken))
        {
            await Save(entity, cancellationToken);
            imported++;
        }

        logger.LogInformation("Импортировано {Imported} сущностей вида {Kind}", imported, kind);
    }

    private async Task Save(GeneratedEntity entity, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();

        switch (entity.EntityCase)
        {
            case GeneratedEntity.EntityOneofCase.Client:
                await scope.ServiceProvider.GetRequiredService<IClientService>()
                    .CreateAsync(new ClientDto
                    {
                        FullName = entity.Client.FullName,
                        Phone = entity.Client.Phone
                    });
                break;

            case GeneratedEntity.EntityOneofCase.Mechanic:
                await scope.ServiceProvider.GetRequiredService<IMechanicService>()
                    .CreateAsync(new MechanicDto
                    {
                        FullName = entity.Mechanic.FullName,
                        Passport = entity.Mechanic.Passport,
                        Specialization = entity.Mechanic.Specialization,
                        Experience = entity.Mechanic.Experience
                    });
                break;

            case GeneratedEntity.EntityOneofCase.WorkType:
                await scope.ServiceProvider.GetRequiredService<IWorkTypeService>()
                    .CreateAsync(new WorkTypeDto
                    {
                        Name = entity.WorkType.Name,
                        Category = entity.WorkType.Category,
                        Price = (decimal)entity.WorkType.Price,
                        Duration = TimeSpan.FromSeconds(entity.WorkType.DurationSeconds)
                    });
                break;

            case GeneratedEntity.EntityOneofCase.Car:
                await scope.ServiceProvider.GetRequiredService<ICarService>()
                    .CreateAsync(new CarDto
                    {
                        LicensePlate = entity.Car.LicensePlate,
                        Brand = entity.Car.Brand,
                        Model = entity.Car.Model,
                        Year = entity.Car.Year,
                        ClientId = await PickClientId(scope, entity.Sequence)
                    });
                break;

            case GeneratedEntity.EntityOneofCase.Order:
                await SaveOrder(scope, entity.Order, entity.Sequence);
                break;
        }
    }

    private static async Task<Guid> PickClientId(IServiceScope scope, int sequence)
    {
        var clients = (await scope.ServiceProvider.GetRequiredService<IClientRepository>().GetAllAsync())
            .Select(client => client.Id)
            .OrderBy(id => id)
            .ToList();

        if (clients.Count == 0)
            throw new InvalidOperationException("Нет клиентов для привязки автомобиля");

        return clients[(sequence - 1) % clients.Count];
    }

    private static async Task SaveOrder(IServiceScope scope, OrderMessage orderMessage, int sequence)
    {
        var services = scope.ServiceProvider;

        var clients = (await services.GetRequiredService<IClientRepository>().GetAllAsync())
            .Select(c => c.Id).OrderBy(id => id).ToList();
        var cars = (await services.GetRequiredService<ICarRepository>().GetAllAsync()).ToList();
        var mechanics = (await services.GetRequiredService<IMechanicRepository>().GetAllAsync())
            .Select(m => m.Id).OrderBy(id => id).ToList();
        var workTypes = (await services.GetRequiredService<IWorkTypeRepository>().GetAllAsync())
            .Select(w => w.Id).OrderBy(id => id).ToList();

        if (clients.Count == 0 || cars.Count == 0 || mechanics.Count == 0 || workTypes.Count == 0)
            throw new InvalidOperationException("Недостаточно данных для создания заказа");

        var clientId = clients[(sequence - 1) % clients.Count];
        var clientCars = cars.Where(c => c.ClientId == clientId).ToList();
        var carId = clientCars.Count > 0
            ? clientCars[(sequence - 1) / clients.Count % clientCars.Count].Id
            : cars[(sequence - 1) % cars.Count].Id;
        var mechanicId = mechanics[(sequence - 1) % mechanics.Count];

        var workIds = new List<Guid>
        {
            workTypes[(sequence - 1) % workTypes.Count]
        };
        if (orderMessage.WorkCount > 1 && workTypes.Count > 1)
        {
            workIds.Add(workTypes[sequence % workTypes.Count]);
        }

        var acceptedAt = DateTime.UtcNow
            .AddDays(-(7 + (sequence - 1) % 10))
            .AddMinutes(-sequence);
        var issuedAt = acceptedAt.AddHours(2);

        await services.GetRequiredService<IOrderService>().CreateAsync(new OrderDto
        {
            CarId = carId,
            ClientId = clientId,
            MechanicId = mechanicId,
            WorkIds = workIds,
            AcceptedAt = acceptedAt,
            IssuedAt = issuedAt
        });
    }
}