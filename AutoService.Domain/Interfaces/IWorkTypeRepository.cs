using AutoService.Domain.Models;

namespace AutoService.Domain.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с видами работ.
/// </summary>
public interface IWorkTypeRepository
{
    /// <summary>
    /// Получить список всех видов работ.
    /// </summary>
    /// <returns>Коллекция всех видов работ.</returns>
    public Task<IEnumerable<WorkType>> GetAllAsync();

    /// <summary>
    /// Получить вид работ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <returns>Вид работ или null, если вид работ не найден.</returns>
    public Task<WorkType?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить новый вид работ.
    /// </summary>
    /// <param name="workType">Объект вида работ.</param>
    /// <returns>Задача сохранения вида работ.</returns>
    public Task AddAsync(WorkType workType);

    /// <summary>
    /// Обновить данные существующего вида работ.
    /// </summary>
    /// <param name="workType">Объект вида работ с обновленными данными.</param>
    /// <returns>Задача сохранения изменений.</returns>
    public Task UpdateAsync(WorkType workType);

    /// <summary>
    /// Удалить вид работ.
    /// </summary>
    /// <param name="workType">Объект вида работ для удаления.</param>
    /// <returns>Задача удаления вида работ.</returns>
    public Task DeleteAsync(WorkType workType);
}