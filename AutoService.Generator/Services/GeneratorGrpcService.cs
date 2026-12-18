using AutoService.Contracts.Dtos;
using AutoService.Contracts.Grpc.Generator;
using AutoService.Generator.Faking;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace AutoService.Generator.Services;

/// <summary>
/// gRPC-сервис потоковой генерации контрактов автосервиса.
/// </summary>
/// <param name="logger">Логгер для записи событий генерации.</param>
public class GeneratorGrpcService(ILogger<GeneratorGrpcService> logger) : GeneratorService.GeneratorServiceBase
{
    private static readonly TimeSpan _itemDelay = TimeSpan.FromMilliseconds(100);

    /// <summary>
    /// Сгенерировать контракты и передать их клиенту потоком.
    /// </summary>
    /// <param name="request">Запрос с видом и количеством генерируемых сущностей.</param>
    /// <param name="responseStream">Поток для отправки сгенерированных сущностей.</param>
    /// <param name="context">Контекст gRPC-вызова.</param>
    /// <returns>Задача выполнения потоковой генерации.</returns>
    /// <exception cref="RpcException">Выбрасывается, если запрошено неположительное количество или неизвестный вид сущности.</exception>
    public override async Task Generate(
        GenerateRequest request,
        IServerStreamWriter<GeneratedEntity> responseStream,
        ServerCallContext context)
    {
        if (request.Count <= 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Количество сущностей должно быть больше нуля"));

        logger.LogInformation("Генерация {Count} сущностей вида {Kind}", request.Count, request.Kind);

        for (var sequence = 1; sequence <= request.Count; sequence++)
        {
            var entity = CreateEntity(request.Kind, sequence);
            await responseStream.WriteAsync(entity, context.CancellationToken);
            await Task.Delay(_itemDelay, context.CancellationToken);
        }
    }

    /// <summary>
    /// Создать очередную сгенерированную сущность указанного вида.
    /// </summary>
    /// <param name="kind">Вид генерируемой сущности.</param>
    /// <param name="sequence">Порядковый номер сущности в потоке.</param>
    /// <returns>Обёртка с сгенерированной сущностью и её порядковым номером.</returns>
    /// <exception cref="RpcException">Выбрасывается при неизвестном виде сущности.</exception>
    private static GeneratedEntity CreateEntity(EntityKind kind, int sequence) => kind switch
    {
        EntityKind.Client => Map(ContractsFaker.Client(), sequence),
        EntityKind.Car => Map(ContractsFaker.Car(), sequence),
        EntityKind.Mechanic => Map(ContractsFaker.Mechanic(), sequence),
        EntityKind.WorkType => Map(ContractsFaker.WorkType(), sequence),
        EntityKind.Order => Map(ContractsFaker.Order(), sequence),
        _ => throw new RpcException(new Status(StatusCode.InvalidArgument, $"Неизвестный вид сущности: {kind}"))
    };

    /// <summary>
    /// Преобразовать DTO клиента в gRPC-сообщение.
    /// </summary>
    /// <param name="client">DTO клиента.</param>
    /// <param name="sequence">Порядковый номер в потоке.</param>
    /// <returns>Сгенерированное gRPC-сообщение с клиентом.</returns>
    private static GeneratedEntity Map(ClientDto client, int sequence) => new()
    {
        Sequence = sequence,
        Client = new ClientMessage { FullName = client.FullName, Phone = client.Phone }
    };

    /// <summary>
    /// Преобразовать DTO автомобиля в gRPC-сообщение.
    /// </summary>
    /// <param name="car">DTO автомобиля.</param>
    /// <param name="sequence">Порядковый номер в потоке.</param>
    /// <returns>Сгенерированное gRPC-сообщение с автомобилем.</returns>
    private static GeneratedEntity Map(CarDto car, int sequence) => new()
    {
        Sequence = sequence,
        Car = new CarMessage
        {
            LicensePlate = car.LicensePlate,
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year
        }
    };

    /// <summary>
    /// Преобразовать DTO механика в gRPC-сообщение.
    /// </summary>
    /// <param name="mechanic">DTO механика.</param>
    /// <param name="sequence">Порядковый номер в потоке.</param>
    /// <returns>Сгенерированное gRPC-сообщение с механиком.</returns>
    private static GeneratedEntity Map(MechanicDto mechanic, int sequence) => new()
    {
        Sequence = sequence,
        Mechanic = new MechanicMessage
        {
            FullName = mechanic.FullName,
            Passport = mechanic.Passport,
            Specialization = mechanic.Specialization,
            Experience = mechanic.Experience
        }
    };

    /// <summary>
    /// Преобразовать DTO вида работ в gRPC-сообщение.
    /// </summary>
    /// <param name="workType">DTO вида работ.</param>
    /// <param name="sequence">Порядковый номер в потоке.</param>
    /// <returns>Сгенерированное gRPC-сообщение с видом работ.</returns>
    private static GeneratedEntity Map(WorkTypeDto workType, int sequence) => new()
    {
        Sequence = sequence,
        WorkType = new WorkTypeMessage
        {
            Name = workType.Name,
            Category = workType.Category,
            Price = (double)workType.Price,
            DurationSeconds = (long)workType.Duration.TotalSeconds
        }
    };

    /// <summary>
    /// Преобразовать DTO заказа в gRPC-сообщение.
    /// </summary>
    /// <param name="order">DTO заказа.</param>
    /// <param name="sequence">Порядковый номер в потоке.</param>
    /// <returns>Сгенерированное gRPC-сообщение с заказом.</returns>
    private static GeneratedEntity Map(OrderDto order, int sequence) => new()
    {
        Sequence = sequence,
        Order = new OrderMessage
        {
            AcceptedAt = Timestamp.FromDateTime(order.AcceptedAt.ToUniversalTime()),
            IssuedAt = order.IssuedAt is { } issuedAt
                ? Timestamp.FromDateTime(issuedAt.ToUniversalTime())
                : null,
            WorkCount = 2
        }
    };
}