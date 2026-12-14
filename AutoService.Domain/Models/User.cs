using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Domain.Models;

/// <summary>
/// Пользователь серверного приложения
/// </summary>
public class User
{
    /// <summary>
    /// Уникальный идентификатор пользователя
    /// </summary>
    [Column("id")]
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Имя пользователя
    /// </summary>
    [Column("username")]
    public required string Username { get; set; }

    /// <summary>
    /// Хеш пароля
    /// </summary>
    [Column("password_hash")]
    public required string PasswordHash { get; set; }
}
