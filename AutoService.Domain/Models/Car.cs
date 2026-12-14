using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Domain.Models;

/// <summary>
/// Характеристики автомобиля
/// </summary>
public class Car
{
    /// <summary>
    /// Уникальный идентификатор авто
    /// </summary>
    [Column("id")]
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Государственный номер
    /// </summary>
    [Column("license_plate")]
    public required string LicensePlate { get; set; }

    /// <summary>
    /// Марка автомобиля
    /// </summary>
    [Column("brand")]
    public required string Brand { get; set; }

    /// <summary>
    /// Модель автомобиля
    /// </summary>
    [Column("model")]
    public required string Model { get; set; }

    /// <summary>
    /// Год выпуска
    /// </summary>
    [Column("year")]
    public int Year { get; set; }

    /// <summary>
    /// Идентификатор клиента, которому принадлежит авто
    /// </summary>
    [Column("client_id")]
    public Guid ClientId { get; set; }

    /// <summary>
    /// Клиент, которому принадлежит авто
    /// </summary>
    public required Client Client { get; set; }
}
