using AutoService.Domain.Data;
using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;

namespace AutoService.Infrastructure.InMemory;

/// <summary>
/// Реализация репозитория клиентов в памяти.
/// </summary>
public class InMemoryClientRepository : IClientRepository
{
    private readonly List<Client> _clients = DataSeed.Clients.ToList();

    /// <summary>
    /// Получить список всех клиентов.
    /// </summary>
    /// <returns>Коллекция всех клиентов из хранилища в памяти.</returns>
    public Task<IEnumerable<Client>> GetAllAsync() => Task.FromResult(_clients.AsEnumerable());

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Клиент или null, если клиент не найден.</returns>
    public Task<Client?> GetByIdAsync(Guid id) => Task.FromResult(_clients.FirstOrDefault(c => c.Id == id));

    /// <summary>
    /// Добавить клиента.
    /// </summary>
    /// <param name="client">Объект клиента для добавления.</param>
    /// <returns>Задача выполнения добавления.</returns>
    public Task AddAsync(Client client)
    {
        _clients.Add(client);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="client">Объект клиента с обновлёнными данными.</param>
    /// <returns>Задача выполнения обновления.</returns>
    public Task UpdateAsync(Client client)
    {
        var index = _clients.FindIndex(c => c.Id == client.Id);
        if (index != -1) _clients[index] = client;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="client">Объект клиента для удаления.</param>
    /// <returns>Задача выполнения удаления.</returns>
    public Task DeleteAsync(Client client)
    {
        _clients.Remove(client);
        return Task.CompletedTask;
    }
}