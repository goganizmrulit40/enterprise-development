using AutoService.Contracts.Dtos;
using Bogus;

namespace AutoService.Generator.Faking;

/// <summary>
/// Генераторы фиктивных контрактов на основе библиотеки Bogus.
/// </summary>
public static class ContractsFaker
{
    private static readonly string[] Brands =
    [
        "Toyota", "Volkswagen", "Hyundai", "Kia", "Lada",
        "Renault", "Skoda", "Nissan", "Ford", "Mazda"
    ];

    private static readonly string[] Specializations =
    [
        "Engine", "Transmission", "Electrical", "Body",
        "Diagnostics", "Suspension", "Brakes", "Painting"
    ];

    private static readonly string[] WorkNames =
    [
        "Диагностика подвески", "Замена тормозных колодок", "Ремонт двигателя",
        "Замена масла ДВС", "Шиномонтаж", "Покраска бампера",
        "Ремонт электропроводки", "Замена сцепления", "Регулировка света фар", "Замена АКБ"
    ];

    private static int _workNameIndex = -1;

    private static readonly Faker<ClientDto> Clients = new Faker<ClientDto>("ru")
        .RuleFor(c => c.Id, _ => Guid.NewGuid())
        .RuleFor(c => c.FullName, f => f.Name.FullName())
        .RuleFor(c => c.Phone, f => $"9{f.Random.Int(100000000, 999999999)}");

    private static readonly Faker<CarDto> Cars = new Faker<CarDto>("ru")
        .RuleFor(c => c.Id, _ => Guid.NewGuid())
        .RuleFor(c => c.LicensePlate, f => Plate(f))
        .RuleFor(c => c.Brand, f => f.PickRandom(Brands))
        .RuleFor(c => c.Model, f => f.Vehicle.Model())
        .RuleFor(c => c.Year, f => f.Random.Int(2005, 2026))
        .RuleFor(c => c.ClientId, _ => Guid.Empty);

    private static readonly Faker<MechanicDto> Mechanics = new Faker<MechanicDto>("ru")
        .RuleFor(m => m.Id, _ => Guid.NewGuid())
        .RuleFor(m => m.FullName, f => f.Name.FullName())
        .RuleFor(m => m.Passport, f => $"{f.Random.Int(1000, 9999)} {f.Random.Int(100000, 999999)}")
        .RuleFor(m => m.Specialization, f => f.PickRandom(Specializations))
        .RuleFor(m => m.Experience, f => f.Random.Int(1, 30));

    private static readonly Faker<WorkTypeDto> WorkTypes = new Faker<WorkTypeDto>("ru")
        .RuleFor(w => w.Id, _ => Guid.NewGuid())
        .RuleFor(w => w.Name, _ => NextWorkName())
        .RuleFor(w => w.Category, f => f.PickRandom(Specializations))
        .RuleFor(w => w.Price, f => f.Random.Int(500, 20000))
        .RuleFor(w => w.Duration, f => TimeSpan.FromMinutes(f.Random.Int(15, 240)));

    private static readonly Faker<OrderDto> Orders = new Faker<OrderDto>("ru")
        .RuleFor(o => o.Id, _ => Guid.NewGuid())
        .RuleFor(o => o.AcceptedAt, f => f.Date.Recent(30))
        .RuleFor(o => o.IssuedAt, (_, o) => o.AcceptedAt.AddHours(2));

    /// <summary>
    /// Сгенерировать контракт клиента.
    /// </summary>
    public static ClientDto Client() => Clients.Generate();

    /// <summary>
    /// Сгенерировать контракт автомобиля (владелец назначается на стороне сервера).
    /// </summary>
    public static CarDto Car() => Cars.Generate();

    /// <summary>
    /// Сгенерировать контракт механика.
    /// </summary>
    public static MechanicDto Mechanic() => Mechanics.Generate();

    /// <summary>
    /// Сгенерировать контракт вида работ.
    /// </summary>
    public static WorkTypeDto WorkType() => WorkTypes.Generate();

    /// <summary>
    /// Сгенерировать контракт заказа.
    /// </summary>
    public static OrderDto Order() => Orders.Generate();

    private static string NextWorkName()
    {
        var index = (int)((uint)Interlocked.Increment(ref _workNameIndex) % WorkNames.Length);
        return WorkNames[index];
    }

    private static string Plate(Faker f)
    {
        var letter = () => (char)f.Random.Int('A', 'Z');
        return $"{letter()}{f.Random.Int(0, 999):000}{letter()}{letter()}{f.Random.Int(0, 99):00}";
    }
}