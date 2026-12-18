using AutoService.Domain.Models;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с клиентами.
/// </summary>
public interface IClientRepository
{
    /// <summary>
    /// Получить список всех клиентов.
    /// </summary>
    /// <returns>Коллекция всех клиентов.</returns>
    public Task<IEnumerable<Client>> GetAllAsync();

    /// <summary>
    /// Получить клиента по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Клиент или null, если клиент не найден.</returns>
    public Task<Client?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="client">Объект клиента.</param>
    /// <returns>Задача сохранения клиента.</returns>
    public Task AddAsync(Client client);

    /// <summary>
    /// Обновить данные существующего клиента.
    /// </summary>
    /// <param name="client">Объект клиента с обновленными данными.</param>
    /// <returns>Задача сохранения изменений.</returns>
    public Task UpdateAsync(Client client);

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="client">Объект клиента для удаления.</param>
    /// <returns>Задача удаления клиента.</returns>
    public Task DeleteAsync(Client client);
}