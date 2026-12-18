using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api.Middlewares;

/// <summary>
/// Middleware для глобальной обработки исключений и логирования.
/// </summary>
/// <param name="next">Делегат следующего middleware в конвейере обработки запроса.</param>
/// <param name="logger">Логгер для записи информации об ошибках.</param>
public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    /// <summary>
    /// Обработать запрос, перехватывая и логируя исключения нижележащего пайплайна.
    /// </summary>
    /// <param name="context">Контекст текущего HTTP-запроса.</param>
    /// <returns>Задача обработки HTTP-запроса.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Запрашиваемый ресурс не найден: {Message}", ex.Message);
            await WriteErrorAsync(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (DbUpdateException ex)
        {
            logger.LogWarning(ex, "Изменение данных нарушает ограничения базы данных");
            await WriteErrorAsync(
                context,
                HttpStatusCode.Conflict,
                "Операция нарушает ограничения базы данных. Проверьте связанные записи и уникальность данных");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошла непредвиденная ошибка: {Message}", ex.Message);
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "Внутренняя ошибка сервера");
        }
    }

    /// <summary>
    /// Записывает сообщение об ошибке в HTTP-ответ.
    /// </summary>
    /// <param name="context">Контекст текущего HTTP-запроса.</param>
    /// <param name="statusCode">HTTP-статус ответа с ошибкой.</param>
    /// <param name="message">Текст сообщения об ошибке.</param>
    /// <returns>Задача записи ответа об ошибке.</returns>
    private static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = message }));
    }
}