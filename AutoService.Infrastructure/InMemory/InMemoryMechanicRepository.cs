using AutoService.Domain.Data;
using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;

namespace AutoService.Infrastructure.InMemory;

/// <summary>
/// Реализация репозитория механиков в памяти.
/// </summary>
public class InMemoryMechanicRepository : IMechanicRepository
{
    private readonly List<Mechanic> _mechanics = DataSeed.Mechanics.ToList();

    /// <summary>
    /// Получить список всех механиков.
    /// </summary>
    /// <returns>Коллекция всех механиков из хранилища в памяти.</returns>
    public Task<IEnumerable<Mechanic>> GetAllAsync() => Task.FromResult(_mechanics.AsEnumerable());

    /// <summary>
    /// Получить механика по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <returns>Механик или null, если механик не найден.</returns>
    public Task<Mechanic?> GetByIdAsync(Guid id) => Task.FromResult(_mechanics.FirstOrDefault(m => m.Id == id));

    /// <summary>
    /// Добавить механика.
    /// </summary>
    /// <param name="mechanic">Объект механика для добавления.</param>
    /// <returns>Задача выполнения добавления.</returns>
    public Task AddAsync(Mechanic mechanic)
    {
        _mechanics.Add(mechanic);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Обновить данные механика.
    /// </summary>
    /// <param name="mechanic">Объект механика с обновлёнными данными.</param>
    /// <returns>Задача выполнения обновления.</returns>
    public Task UpdateAsync(Mechanic mechanic)
    {
        var index = _mechanics.FindIndex(m => m.Id == mechanic.Id);
        if (index != -1) _mechanics[index] = mechanic;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Удалить механика.
    /// </summary>
    /// <param name="mechanic">Объект механика для удаления.</param>
    /// <returns>Задача выполнения удаления.</returns>
    public Task DeleteAsync(Mechanic mechanic)
    {
        _mechanics.Remove(mechanic);
        return Task.CompletedTask;
    }
}