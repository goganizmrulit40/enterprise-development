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
/// <param name="generatorClient">gRPC-клиент сервиса генерации данных.</param>
/// <param name="scopeFactory">Фабрика DI-скоупов для получения сервисов и репозиториев.</param>
/// <param name="logger">Логгер для записи хода импорта.</param>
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
    /// <param name="stoppingToken">Токен отмены фонового сервиса.</param>
    /// <returns>Задача выполнения фонового импорта.</returns>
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

    /// <summary>
    /// Импортировать указанный вид сущностей с повторными попытками при ошибке подключения.
    /// </summary>
    /// <param name="kind">Вид импортируемых сущностей.</param>
    /// <param name="count">Количество запрашиваемых сущностей.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача выполнения импорта с ретраями.</returns>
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

    /// <summary>
    /// Вычитать поток сущностей указанного вида от генератора и сохранить их.
    /// </summary>
    /// <param name="kind">Вид импортируемых сущностей.</param>
    /// <param name="count">Количество запрашиваемых сущностей.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача чтения потока и сохранения сущностей.</returns>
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

    /// <summary>
    /// Сохранить одну сгенерированную сущность через сервисный слой.
    /// </summary>
    /// <param name="entity">Сгенерированная сущность.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача сохранения сущности.</returns>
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

    /// <summary>
    /// Выбрать идентификатор клиента для привязки автомобиля по кругу.
    /// </summary>
    /// <param name="scope">DI-скоуп для доступа к репозиторию клиентов.</param>
    /// <param name="sequence">Порядковый номер автомобиля в потоке.</param>
    /// <returns>Идентификатор клиента-владельца автомобиля.</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если в базе нет клиентов.</exception>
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

    /// <summary>
    /// Создать заказ по полученному сообщению генератора.
    /// </summary>
    /// <param name="scope">DI-скоуп для доступа к репозиториям и сервису заказов.</param>
    /// <param name="orderMessage">Сообщение заказа от генератора.</param>
    /// <param name="sequence">Порядковый номер заказа в потоке.</param>
    /// <returns>Задача создания заказа.</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если не хватает связанных сущностей.</exception>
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