using AutoService.Domain.Models;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория пользователей.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Получить пользователя по имени.
    /// </summary>
    /// <param name="username">Имя пользователя.</param>
    /// <returns>Найденный пользователь или null, если пользователь не найден.</returns>
    public Task<User?> GetByUsernameAsync(string username);
}