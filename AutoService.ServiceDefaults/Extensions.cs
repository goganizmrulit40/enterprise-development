using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Microsoft.Extensions.Hosting;

/// <summary>
/// Стандартные настройки сервисов .NET Aspire: OpenTelemetry, проверки работоспособности,
/// service discovery и устойчивость HTTP-клиентов.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Добавить сервису стандартные настройки Aspire.
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения.</typeparam>
    /// <param name="builder">Построитель приложения.</param>
    /// <returns>Тот же построитель приложения для цепочки вызовов.</returns>
    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.ConfigureOpenTelemetry();

        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        return builder;
    }

    /// <summary>
    /// Настроить OpenTelemetry: трассировку, метрики и логи с экспортом по OTLP.
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения.</typeparam>
    /// <param name="builder">Построитель приложения.</param>
    /// <returns>Тот же построитель приложения для цепочки вызовов.</returns>
    public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation())
            .WithTracing(tracing => tracing
                .AddSource(builder.Environment.ApplicationName)
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .UseOtlpExporter();

        return builder;
    }

    /// <summary>
    /// Добавить стандартные проверки работоспособности.
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения.</typeparam>
    /// <param name="builder">Построитель приложения.</param>
    /// <returns>Тот же построитель приложения для цепочки вызовов.</returns>
    public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);
        return builder;
    }

    /// <summary>
    /// Сопоставить стандартные эндпоинты проверок работоспособности.
    /// </summary>
    /// <param name="app">Экземпляр веб-приложения.</param>
    /// <returns>Тот же экземпляр веб-приложения для цепочки вызовов.</returns>
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseHealthChecks("/health");
            app.UseHealthChecks("/alive", new HealthCheckOptions
            {
                Predicate = registration => registration.Tags.Contains("live")
            });
        }

        return app;
    }
}