using AutoService.Contracts.Dtos;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис для управления клиентами.
/// </summary>
/// <param name="repository">Репозиторий клиентов.</param>
public class ClientService(IClientRepository repository) : IClientService
{
    /// <summary>
    /// Получить список всех клиентов.
    /// </summary>
    /// <returns>Коллекция DTO всех клиентов.</returns>
    public async Task<IEnumerable<ClientDto>> GetAllAsync()
    {
        var clients = await repository.GetAllAsync();
        return clients.Select(c => new ClientDto { Id = c.Id, FullName = c.FullName, Phone = c.Phone });
    }

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>DTO клиента или null, если клиент не найден.</returns>
    public async Task<ClientDto?> GetByIdAsync(Guid id)
    {
        var client = await repository.GetByIdAsync(id);
        if (client == null) return null;
        return new ClientDto { Id = client.Id, FullName = client.FullName, Phone = client.Phone };
    }

    /// <summary>
    /// Добавить нового клиента.
    /// </summary>
    /// <param name="clientDto">Данные нового клиента.</param>
    /// <returns>Созданный DTO клиента с присвоенным идентификатором.</returns>
    public async Task<ClientDto> CreateAsync(ClientDto clientDto)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            FullName = clientDto.FullName,
            Phone = clientDto.Phone
        };
        await repository.AddAsync(client);
        clientDto.Id = client.Id;
        return clientDto;
    }

    /// <summary>
    /// Обновить данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="clientDto">Новые данные клиента.</param>
    /// <returns>Задача выполнения обновления.</returns>
    /// <exception cref="KeyNotFoundException">Выбрасывается, если клиент не найден.</exception>
    public async Task UpdateAsync(Guid id, ClientUpdateDto clientDto)
    {
        var client = await repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Клиент с id {id} не найден");

        client.FullName = clientDto.FullName;
        client.Phone = clientDto.Phone;
        await repository.UpdateAsync(client);
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Задача выполнения удаления.</returns>
    public async Task DeleteAsync(Guid id)
    {
        var client = await repository.GetByIdAsync(id);
        if (client == null) return;
        await repository.DeleteAsync(client);
    }
}