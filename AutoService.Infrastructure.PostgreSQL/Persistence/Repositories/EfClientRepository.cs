using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория клиентов на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfClientRepository(AutoServiceDbContext context) : IClientRepository
{
    /// <summary>
    /// Получить список всех клиентов.
    /// </summary>
    /// <returns>Коллекция всех клиентов.</returns>
    public async Task<IEnumerable<Client>> GetAllAsync() => await context.Clients.ToListAsync();

    /// <summary>
    /// Получить клиента по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Клиент или null, если клиент не найден.</returns>
    public async Task<Client?> GetByIdAsync(Guid id) => await context.Clients.FirstOrDefaultAsync(c => c.Id == id);

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="client">Добавляемый клиент.</param>
    /// <returns>Задача сохранения клиента в базе данных.</returns>
    public async Task AddAsync(Client client)
    {
        context.Clients.Add(client);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные существующего клиента.
    /// </summary>
    /// <param name="client">Клиент с обновлёнными данными.</param>
    /// <returns>Задача сохранения изменений в базе данных.</returns>
    public async Task UpdateAsync(Client client)
    {
        var existing = await context.Clients.FindAsync(client.Id);
        if (existing is null) return;

        existing.FullName = client.FullName;
        existing.Phone = client.Phone;

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="client">Удаляемый клиент.</param>
    /// <returns>Задача удаления клиента из базы данных.</returns>
    public async Task DeleteAsync(Client client)
    {
        context.Clients.Remove(client);
        await context.SaveChangesAsync();
    }
}