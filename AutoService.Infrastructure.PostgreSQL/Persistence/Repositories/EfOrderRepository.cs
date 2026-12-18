using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория заказов на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfOrderRepository(AutoServiceDbContext context) : IOrderRepository
{
    /// <summary>
    /// Получить список всех заказов.
    /// </summary>
    /// <returns>Коллекция всех заказов с загруженными видами работ.</returns>
    public async Task<IEnumerable<Order>> GetAllAsync() =>
        await context.Orders.Include(o => o.Works).ToListAsync();

    /// <summary>
    /// Получить заказ по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>Заказ с загруженными видами работ или null, если заказ не найден.</returns>
    public async Task<Order?> GetByIdAsync(Guid id) =>
        await context.Orders.Include(o => o.Works).FirstOrDefaultAsync(o => o.Id == id);

    /// <summary>
    /// Добавить новый заказ.
    /// </summary>
    /// <param name="order">Добавляемый заказ.</param>
    /// <returns>Задача сохранения заказа в базе данных.</returns>
    public async Task AddAsync(Order order)
    {
        foreach (var work in order.Works)
            context.WorkTypes.Attach(work);

        context.Orders.Add(order);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные существующего заказа.
    /// </summary>
    /// <param name="order">Заказ с обновлёнными данными.</param>
    /// <returns>Задача сохранения изменений в базе данных.</returns>
    public async Task UpdateAsync(Order order)
    {
        var existing = await context.Orders.Include(o => o.Works).FirstOrDefaultAsync(o => o.Id == order.Id);
        if (existing is null) return;

        existing.CarId = order.CarId;
        existing.ClientId = order.ClientId;
        existing.MechanicId = order.MechanicId;
        existing.AcceptedAt = order.AcceptedAt;
        existing.IssuedAt = order.IssuedAt;
        existing.Works = order.Works;

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить заказ.
    /// </summary>
    /// <param name="order">Удаляемый заказ.</param>
    /// <returns>Задача удаления заказа из базы данных.</returns>
    public async Task DeleteAsync(Order order)
    {
        context.Orders.Remove(order);
        await context.SaveChangesAsync();
    }
}