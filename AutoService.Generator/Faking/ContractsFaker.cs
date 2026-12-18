using AutoService.Contracts.Dtos;
using Bogus;

namespace AutoService.Generator.Faking;

/// <summary>
/// Генераторы фиктивных контрактов на основе библиотеки Bogus.
/// </summary>
public static class ContractsFaker
{
    private static readonly string[] _brands =
    [
        "Toyota", "Volkswagen", "Hyundai", "Kia", "Lada",
        "Renault", "Skoda", "Nissan", "Ford", "Mazda"
    ];

    private static readonly string[] _specializations =
    [
        "Engine", "Transmission", "Electrical", "Body",
        "Diagnostics", "Suspension", "Brakes", "Painting"
    ];

    private static readonly string[] _workNames =
    [
        "Диагностика подвески", "Замена тормозных колодок", "Ремонт двигателя",
        "Замена масла ДВС", "Шиномонтаж", "Покраска бампера",
        "Ремонт электропроводки", "Замена сцепления", "Регулировка света фар", "Замена АКБ"
    ];

    private static int _workNameIndex = -1;

    private static readonly Faker<ClientDto> _clients = new Faker<ClientDto>("ru")
        .RuleFor(c => c.Id, _ => Guid.NewGuid())
        .RuleFor(c => c.FullName, f => f.Name.FullName())
        .RuleFor(c => c.Phone, f => $"9{f.Random.Int(100000000, 999999999)}");

    private static readonly Faker<CarDto> _cars = new Faker<CarDto>("ru")
        .RuleFor(c => c.Id, _ => Guid.NewGuid())
        .RuleFor(c => c.LicensePlate, f => Plate(f))
        .RuleFor(c => c.Brand, f => f.PickRandom(_brands))
        .RuleFor(c => c.Model, f => f.Vehicle.Model())
        .RuleFor(c => c.Year, f => f.Random.Int(2005, 2026))
        .RuleFor(c => c.ClientId, _ => Guid.Empty);

    private static readonly Faker<MechanicDto> _mechanics = new Faker<MechanicDto>("ru")
        .RuleFor(m => m.Id, _ => Guid.NewGuid())
        .RuleFor(m => m.FullName, f => f.Name.FullName())
        .RuleFor(m => m.Passport, f => $"{f.Random.Int(1000, 9999)} {f.Random.Int(100000, 999999)}")
        .RuleFor(m => m.Specialization, f => f.PickRandom(_specializations))
        .RuleFor(m => m.Experience, f => f.Random.Int(1, 30));

    private static readonly Faker<WorkTypeDto> _workTypes = new Faker<WorkTypeDto>("ru")
        .RuleFor(w => w.Id, _ => Guid.NewGuid())
        .RuleFor(w => w.Name, _ => NextWorkName())
        .RuleFor(w => w.Category, f => f.PickRandom(_specializations))
        .RuleFor(w => w.Price, f => f.Random.Int(500, 20000))
        .RuleFor(w => w.Duration, f => TimeSpan.FromMinutes(f.Random.Int(15, 240)));

    private static readonly Faker<OrderDto> _orders = new Faker<OrderDto>("ru")
        .RuleFor(o => o.Id, _ => Guid.NewGuid())
        .RuleFor(o => o.AcceptedAt, f => f.Date.Recent(30))
        .RuleFor(o => o.IssuedAt, (_, o) => o.AcceptedAt.AddHours(2));

    /// <summary>
    /// Сгенерировать контракт клиента.
    /// </summary>
    /// <returns>DTO клиента со случайными ФИО и телефоном.</returns>
    public static ClientDto Client() => _clients.Generate();

    /// <summary>
    /// Сгенерировать контракт автомобиля (владелец назначается на стороне сервера).
    /// </summary>
    /// <returns>DTO автомобиля со случайными данными.</returns>
    public static CarDto Car() => _cars.Generate();

    /// <summary>
    /// Сгенерировать контракт механика.
    /// </summary>
    /// <returns>DTO механика со случайными данными.</returns>
    public static MechanicDto Mechanic() => _mechanics.Generate();

    /// <summary>
    /// Сгенерировать контракт вида работ.
    /// </summary>
    /// <returns>DTO вида работ со случайными данными.</returns>
    public static WorkTypeDto WorkType() => _workTypes.Generate();

    /// <summary>
    /// Сгенерировать контракт заказа.
    /// </summary>
    /// <returns>DTO заказа со случайными датами.</returns>
    public static OrderDto Order() => _orders.Generate();

    /// <summary>
    /// Получить следующее название вида работ по кругу.
    /// </summary>
    /// <returns>Уникальное в пределах цикла название работы.</returns>
    private static string NextWorkName()
    {
        var index = (int)((uint)Interlocked.Increment(ref _workNameIndex) % _workNames.Length);
        return _workNames[index];
    }

    /// <summary>
    /// Сгенерировать случайный государственный номер автомобиля.
    /// </summary>
    /// <param name="f">Экземпляр Faker для генерации случайных символов и цифр.</param>
    /// <returns>Строка государственного номера.</returns>
    private static string Plate(Faker f)
    {
        var letter = () => (char)f.Random.Int('A', 'Z');
        return $"{letter()}{f.Random.Int(0, 999):000}{letter()}{letter()}{f.Random.Int(0, 99):00}";
    }
}