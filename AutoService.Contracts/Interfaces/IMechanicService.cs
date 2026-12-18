using AutoService.Contracts.Dtos;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис для работы с механиками.
/// </summary>
public interface IMechanicService
{
    /// <summary>
    /// Получить список всех механиков.
    /// </summary>
    /// <returns>Коллекция DTO всех механиков.</returns>
    public Task<IEnumerable<MechanicDto>> GetAllAsync();

    /// <summary>
    /// Получить механика по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <returns>DTO механика или null, если механик не найден.</returns>
    public Task<MechanicDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Добавить нового механика.
    /// </summary>
    /// <param name="mechanicDto">Данные нового механика.</param>
    /// <returns>Созданный DTO механика с присвоенным идентификатором.</returns>
    public Task<MechanicDto> CreateAsync(MechanicDto mechanicDto);

    /// <summary>
    /// Обновить данные механика.
    /// </summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <param name="mechanicDto">Новые данные механика.</param>
    /// <returns>Задача выполнения обновления.</returns>
    public Task UpdateAsync(Guid id, MechanicUpdateDto mechanicDto);

    /// <summary>
    /// Удалить механика по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор механика.</param>
    /// <returns>Задача выполнения удаления.</returns>
    public Task DeleteAsync(Guid id);
}