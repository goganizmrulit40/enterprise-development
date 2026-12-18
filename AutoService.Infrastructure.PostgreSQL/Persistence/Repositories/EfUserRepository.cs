using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория пользователей на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfUserRepository(AutoServiceDbContext context) : IUserRepository
{
    /// <summary>
    /// Получить пользователя по имени.
    /// </summary>
    /// <param name="username">Имя пользователя.</param>
    /// <returns>Найденный пользователь или null, если пользователь не найден.</returns>
    public async Task<User?> GetByUsernameAsync(string username) =>
        await context.Users.FirstOrDefaultAsync(u => u.Username == username);
}