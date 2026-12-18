using AutoService.Domain.Interfaces;
using AutoService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence.Repositories;

/// <summary>
/// Реализация репозитория автомобилей на Entity Framework Core.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
public class EfCarRepository(AutoServiceDbContext context) : ICarRepository
{
    /// <summary>
    /// Получить список всех автомобилей.
    /// </summary>
    /// <returns>Коллекция всех автомобилей.</returns>
    public async Task<IEnumerable<Car>> GetAllAsync() => await context.Cars.ToListAsync();

    /// <summary>
    /// Получить автомобиль по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор автомобиля.</param>
    /// <returns>Автомобиль или null, если автомобиль не найден.</returns>
    public async Task<Car?> GetByIdAsync(Guid id) => await context.Cars.FirstOrDefaultAsync(c => c.Id == id);

    /// <summary>
    /// Добавить новый автомобиль.
    /// </summary>
    /// <param name="car">Добавляемый автомобиль.</param>
    /// <returns>Задача сохранения автомобиля в базе данных.</returns>
    public async Task AddAsync(Car car)
    {
        context.Cars.Add(car);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Обновить данные существующего автомобиля.
    /// </summary>
    /// <param name="car">Автомобиль с обновлёнными данными.</param>
    /// <returns>Задача сохранения изменений в базе данных.</returns>
    public async Task UpdateAsync(Car car)
    {
        var existing = await context.Cars.FindAsync(car.Id);
        if (existing is null) return;

        existing.LicensePlate = car.LicensePlate;
        existing.Brand = car.Brand;
        existing.Model = car.Model;
        existing.Year = car.Year;
        existing.ClientId = car.ClientId;

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить автомобиль.
    /// </summary>
    /// <param name="car">Удаляемый автомобиль.</param>
    /// <returns>Задача удаления автомобиля из базы данных.</returns>
    public async Task DeleteAsync(Car car)
    {
        context.Cars.Remove(car);
        await context.SaveChangesAsync();
    }
}