using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория механиков на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfMechanicRepository(AutoServiceDbContext context) : IMechanicRepository
{
    /// <summary>
    /// Получить список всех механиков.
    /// </summary>
    /// <returns>Коллекция всех механиков.</returns>
    public async Task<IEnumerable<Mechanic>> GetAllAsync() => await context.Mechanics.ToListAsync();

    /// <summary>
    /// Получить механика по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <returns>Механик или null, если механик не найден.</returns>
    public async Task<Mechanic?> GetByIdAsync(Guid id) => await context.Mechanics.FirstOrDefaultAsync(m => m.Id == id);

    /// <summary>
    /// Добавить нового механика.
    /// </summary>
    /// <param name="mechanic">Добавляемый механик.</param>
    /// <returns>Задача сохранения механика в базе данных.</returns>
    public async Task AddAsync(Mechanic mechanic)
    {
        context.Mechanics.Add(mechanic);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные существующего механика.
    /// </summary>
    /// <param name="mechanic">Механик с обновлёнными данными.</param>
    /// <returns>Задача сохранения изменений в базе данных.</returns>
    public async Task UpdateAsync(Mechanic mechanic)
    {
        var existing = await context.Mechanics.FindAsync(mechanic.Id);
        if (existing is null) return;

        existing.Passport = mechanic.Passport;
        existing.FullName = mechanic.FullName;
        existing.Specialization = mechanic.Specialization;
        existing.Experience = mechanic.Experience;

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить механика.
    /// </summary>
    /// <param name="mechanic">Удаляемый механик.</param>
    /// <returns>Задача удаления механика из базы данных.</returns>
    public async Task DeleteAsync(Mechanic mechanic)
    {
        context.Mechanics.Remove(mechanic);
        await context.SaveChangesAsync();
    }
}