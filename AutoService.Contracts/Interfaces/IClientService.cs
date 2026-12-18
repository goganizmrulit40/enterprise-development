using AutoService.Contracts.Dtos;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис для работы с клиентами.
/// </summary>
public interface IClientService
{
    /// <summary>
    /// Получить список всех клиентов.
    /// </summary>
    /// <returns>Коллекция DTO всех клиентов.</returns>
    public Task<IEnumerable<ClientDto>> GetAllAsync();

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>DTO клиента или null, если клиент не найден.</returns>
    public Task<ClientDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="clientDto">Данные нового клиента.</param>
    /// <returns>Созданный DTO клиента с присвоенным идентификатором.</returns>
    public Task<ClientDto> CreateAsync(ClientDto clientDto);

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="clientDto">Новые данные клиента.</param>
    /// <returns>Задача выполнения обновления.</returns>
    public Task UpdateAsync(Guid id, ClientUpdateDto clientDto);

    /// <summary>
    /// Удалить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Задача выполнения удаления.</returns>
    public Task DeleteAsync(Guid id);
}