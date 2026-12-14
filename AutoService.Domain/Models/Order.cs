using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Domain.Models;

/// <summary>
/// Заказ в автосервисе, который всё связывает - клиента, его авто, механика и список работ
/// </summary>
public class Order
{
    /// <summary>
    /// Уникальный идентификатор заказа
    /// </summary>
    [Column("id")]
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Ссылка на авто по Id
    /// </summary>
    [Column("car_id")]
    public Guid CarId { get; set; }

    /// <summary>
    /// Автомобиль, который обслуживается по заказу
    /// </summary>
    public required Car Car { get; set; }

    /// <summary>
    /// Ссылка на клиента
    /// </summary>
    [Column("client_id")]
    public Guid ClientId { get; set; }

    /// <summary>
    /// Клиент, оформивший заказ
    /// </summary>
    public required Client Client { get; set; }

    /// <summary>
    /// Ссылка на механика
    /// </summary>
    [Column("mechanic_id")]
    public Guid MechanicId { get; set; }

    /// <summary>
    /// Механик, назначенный на заказ
    /// </summary>
    public required Mechanic Mechanic { get; set; }

    /// <summary>
    /// Список видов работ
    /// </summary>
    public required List<WorkType> Works { get; set; } = [];

    /// <summary>
    /// Дата и время приёма авто
    /// </summary>
    [Column("accepted_at")]
    public DateTime AcceptedAt { get; set; }

    /// <summary>
    /// Дата и время выдачи авто (null - не выдан)
    /// </summary>
    [Column("issued_at")]
    public DateTime? IssuedAt { get; set; }

    /// <summary>
    /// Итоговая стоимость
    /// </summary>
    public decimal TotalCost => Works.Sum(w => w.Price);
}
