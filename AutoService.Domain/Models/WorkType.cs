using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Domain.Models;

/// <summary>
/// Вид работ в автосервисе
/// </summary>
public class WorkType
{
    /// <summary>
    /// Уникальный идентификатор вида работ
    /// </summary>
    [Column("id")]
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Название работы
    /// </summary>
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Категория работы
    /// </summary>
    [Column("category")]
    public required string Category { get; set; }

    /// <summary>
    /// Стоимость работы, р.
    /// </summary>
    [Column("price")]
    public decimal Price { get; set; }

    /// <summary>
    /// Продолжительность работы
    /// </summary>
    [Column("duration")]
    public TimeSpan Duration { get; set; }
}
