using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Domain.Models;

/// <summary>
/// Механик автосервиса
/// </summary>
public class Mechanic
{
    /// <summary>
    /// Уникальный идентификатор механика
    /// </summary>
    [Column("id")]
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Номер паспорта
    /// </summary>
    [Column("passport")]
    public required string Passport { get; set; }

    /// <summary>
    /// ФИО механика
    /// </summary>
    [Column("full_name")]
    public required string FullName { get; set; }

    /// <summary>
    /// Специализация механика
    /// </summary>
    [Column("specialization")]
    public Specialization Specialization { get; set; }

    /// <summary>
    /// Стаж работы, г.
    /// </summary>
    [Column("experience")]
    public int Experience { get; set; }
}
