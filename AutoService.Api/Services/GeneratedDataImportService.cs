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
    private static readonly TimeSpan StartupDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Дождаться готовности зависимостей и импортировать сгенерированные данные.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(StartupDelay, stoppingToken);

        await ImportWithRetry(EntityKind.Client, 10, stoppingToken);
        await ImportWithRetry(EntityKind.Mechanic, 5, stoppingToken);
        await ImportWithRetry(EntityKind.WorkType, 5, stoppingToken);
        await ImportWithRetry(EntityKind.Car, 10, stoppingToken);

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
                logger.LogWarning(ex, "Не удалось получить данные от генератора, повтор через {Delay}", RetryDelay);
                await Task.Delay(RetryDelay, cancellationToken);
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
                        ClientId = await PickRandomClientId(scope)
                    });
                break;
        }
    }

    private static async Task<Guid> PickRandomClientId(IServiceScope scope)
    {
        var clients = (await scope.ServiceProvider.GetRequiredService<IClientRepository>().GetAllAsync())
            .Select(client => client.Id)
            .ToList();
        return clients[Random.Shared.Next(clients.Count)];
    }
}
