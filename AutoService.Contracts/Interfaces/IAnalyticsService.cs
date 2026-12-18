using AutoService.Contracts.Dtos;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис для аналитических запросов.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Получить механиков, специализирующихся на выбранном виде работ.
    /// </summary>
    /// <param name="workName">Название вида работ.</param>
    /// <returns>Коллекция DTO механиков, специализирующихся на указанной работе.</returns>
    public Task<IEnumerable<MechanicReportDto>> GetMechanicsByWorkAsync(string workName);

    /// <summary>
    /// Получить клиентов, чьи автомобили обслуживались у указанного механика, с сортировкой по ФИО.
    /// </summary>
    /// <param name="mechanicId">Идентификатор механика.</param>
    /// <returns>Коллекция DTO клиентов указанного механика, упорядоченная по ФИО.</returns>
    public Task<IEnumerable<ClientMechanicReportDto>> GetClientsByMechanicAsync(Guid mechanicId);

    /// <summary>
    /// Получить клиентов с повторными обращениями за последний месяц.
    /// </summary>
    /// <returns>Коллекция DTO клиентов с повторными обращениями за последний месяц.</returns>
    public Task<IEnumerable<RepeatClientReportDto>> GetRepeatClientsAsync();

    /// <summary>
    /// Подсчитать суммарную стоимость работ для выбранного заказа.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <returns>Суммарная стоимость работ для указанного заказа.</returns>
    public Task<decimal> GetOrderTotalCostAsync(Guid orderId);

    /// <summary>
    /// Получить пять наиболее частых видов работ.
    /// </summary>
    /// <returns>Коллекция из пяти наиболее частых видов работ с количеством обращений.</returns>
    public Task<IEnumerable<TopWorkReportDto>> GetTop5WorksAsync();
}