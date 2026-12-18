using AutoService.Contracts.Dtos;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Контроллер для управления видами работ.
/// </summary>
/// <param name="workService">Сервис для работы с видами работ.</param>
[ApiController]
[Route("api/[controller]")]
public class WorksController(IWorkTypeService workService) : ControllerBase
{
    /// <summary>
    /// Получить список всех видов работ.
    /// </summary>
    /// <returns>Список всех видов работ.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkTypeDto>>> GetAll()
    {
        return Ok(await workService.GetAllAsync());
    }

    /// <summary>
    /// Получить вид работ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <returns>Данные вида работ или 404, если вид работ не найден.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkTypeDto>> GetById(Guid id)
    {
        var work = await workService.GetByIdAsync(id);
        if (work == null) return NotFound();
        return Ok(work);
    }

    /// <summary>
    /// Добавить новый вид работ.
    /// </summary>
    /// <param name="newWork">Данные нового вида работ.</param>
    /// <returns>Созданный вид работ и ссылка на получение по идентификатору.</returns>
    [HttpPost]
    public async Task<ActionResult<WorkTypeDto>> Create([FromBody] WorkTypeDto newWork)
    {
        var created = await workService.CreateAsync(newWork);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновить данные вида работ.
    /// </summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <param name="updatedWork">Новые данные вида работ.</param>
    /// <returns>Результат выполнения обновления (204 No Content).</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] WorkTypeUpdateDto updatedWork)
    {
        await workService.UpdateAsync(id, updatedWork);
        return NoContent();
    }

    /// <summary>
    /// Удалить вид работ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор вида работ.</param>
    /// <returns>Результат выполнения удаления (204 No Content).</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await workService.DeleteAsync(id);
        return NoContent();
    }
}