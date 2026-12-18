using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория видов работ на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfWorkTypeRepository(AutoServiceDbContext context) : IWorkTypeRepository
{
    /// <summary>
    /// Получить список всех видов работ.
    /// </summary>
    /// <returns>Коллекция всех видов работ.</returns>
    public async Task<IEnumerable<WorkType>> GetAllAsync() => await context.WorkTypes.ToListAsync();

    /// <summary>
    /// Получить вид работ по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <returns>Вид работ или null, если вид работ не найден.</returns>
    public async Task<WorkType?> GetByIdAsync(Guid id) => await context.WorkTypes.FirstOrDefaultAsync(w => w.Id == id);

    /// <summary>
    /// Добавить новый вид работ.
    /// </summary>
    /// <param name="workType">Добавляемый вид работ.</param>
    /// <returns>Задача сохранения вида работ в базе данных.</returns>
    public async Task AddAsync(WorkType workType)
    {
        context.WorkTypes.Add(workType);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные существующего вида работ.
    /// </summary>
    /// <param name="workType">Вид работ с обновлёнными данными.</param>
    /// <returns>Задача сохранения изменений в базе данных.</returns>
    public async Task UpdateAsync(WorkType workType)
    {
        var existing = await context.WorkTypes.FindAsync(workType.Id);
        if (existing is null) return;

        existing.Name = workType.Name;
        existing.Category = workType.Category;
        existing.Price = workType.Price;
        existing.Duration = workType.Duration;

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить вид работ.
    /// </summary>
    /// <param name="workType">Удаляемый вид работ.</param>
    /// <returns>Задача удаления вида работ из базы данных.</returns>
    public async Task DeleteAsync(WorkType workType)
    {
        context.WorkTypes.Remove(workType);
        await context.SaveChangesAsync();
    }
}