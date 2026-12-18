using AutoService.Domain.Data;
using AutoService.Domain.Models;

namespace AutoService.Tests;

/// <summary>
/// Фикстура для юнит-тестов, предоставляющая доступ к начальным данным из DataSeed.
/// </summary>
public class AutoServiceFixture
{
    /// <summary>
    /// Список клиентов автосервиса из начальных данных.
    /// </summary>
    public List<Client> Clients { get; } = DataSeed.Clients;

    /// <summary>
    /// Список автомобилей клиентов из начальных данных.
    /// </summary>
    public List<Car> Cars { get; } = DataSeed.Cars;

    /// <summary>
    /// Список механиков автосервиса из начальных данных.
    /// </summary>
    public List<Mechanic> Mechanics { get; } = DataSeed.Mechanics;

    /// <summary>
    /// Список видов работ автосервиса из начальных данных.
    /// </summary>
    public List<WorkType> Works { get; } = DataSeed.Works;

    /// <summary>
    /// Список заказов автосервиса из начальных данных.
    /// </summary>
    public List<Order> Orders { get; } = DataSeed.Orders;
}