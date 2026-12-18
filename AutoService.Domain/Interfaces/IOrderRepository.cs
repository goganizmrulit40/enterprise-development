using AutoService.Domain.Models;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с заказами.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Получить список всех заказов.
    /// </summary>
    /// <returns>Коллекция всех заказов.</returns>
    public Task<IEnumerable<Order>> GetAllAsync();

    /// <summary>
    /// Получить заказ по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>Заказ или null, если заказ не найден.</returns>
    public Task<Order?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить новый заказ.
    /// </summary>
    /// <param name="order">Объект заказа.</param>
    /// <returns>Задача сохранения заказа.</returns>
    public Task AddAsync(Order order);

    /// <summary>
    /// Обновить данные существующего заказа.
    /// </summary>
    /// <param name="order">Объект заказа с обновленными данными.</param>
    /// <returns>Задача сохранения изменений.</returns>
    public Task UpdateAsync(Order order);

    /// <summary>
    /// Удалить заказ.
    /// </summary>
    /// <param name="order">Объект заказа для удаления.</param>
    /// <returns>Задача удаления заказа.</returns>
    public Task DeleteAsync(Order order);
}