using System.Net.Http.Headers;
using System.Net.Http.Json;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using AutoService.Contracts.Dtos;

namespace AutoService.IntegrationTests;

/// <summary>
/// Фикстура, которая один раз поднимает оркестратор Aspire со всеми ресурсами
/// и переиспользует его во всех интеграционных тестах коллекции.
/// </summary>
public sealed class AspireAppFixture : IAsyncLifetime
{
    private static readonly TimeSpan _startupTimeout = TimeSpan.FromMinutes(5);

    private readonly CancellationTokenSource _cts = new(_startupTimeout);
    private DistributedApplication? _app;

    /// <summary>
    /// Запущенное распределенное приложение (API + PostgreSQL + Generator).
    /// </summary>
    public DistributedApplication App => _app
        ?? throw new InvalidOperationException("Приложение не запущено: InitializeAsync не вызывался.");

    /// <summary>
    /// Поднять оркестратор Aspire и дождаться завершения фонового импорта данных.
    /// </summary>
    /// <returns>Задача инициализации фикстуры.</returns>
    public async ValueTask InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.AutoService_AppHost>(_cts.Token);
        var app = await appHost.BuildAsync(_cts.Token);
        await app.StartAsync(_cts.Token);
        _app = app;

        await WaitForImportCompletedAsync(app, _cts.Token);
    }

    /// <summary>
    /// Дождаться завершения фонового импорта данных через опрос API.
    /// </summary>
    /// <param name="app">Запущенное распределённое приложение Aspire.</param>
    /// <param name="cancellationToken">Токен отмены ожидания.</param>
    /// <returns>Задача ожидания готовности данных.</returns>
    /// <exception cref="TimeoutException">Выбрасывается, если импорт не завершился за отведённое время.</exception>
    private static async Task WaitForImportCompletedAsync(DistributedApplication app, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(90));

        var httpClient = app.CreateHttpClient("autoservice-api", "http");

        while (!timeout.IsCancellationRequested)
        {
            try
            {
                var loginResponse = await httpClient.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
                {
                    Username = "admin",
                    Password = "Admin123!"
                }, timeout.Token);

                if (loginResponse.IsSuccessStatusCode)
                {
                    var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(timeout.Token);
                    if (login is not null)
                    {
                        httpClient.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue("Bearer", login.Token);

                        var carsResponse = await httpClient.GetAsync("/api/cars", timeout.Token);
                        if (carsResponse.IsSuccessStatusCode)
                        {
                            var cars = await carsResponse.Content.ReadFromJsonAsync<List<CarDto>>(timeout.Token);
                            if (cars is { Count: > 0 } && cars.All(c => c.ClientId != Guid.Empty))
                            {
                                var worksResponse = await httpClient.GetAsync("/api/reports/top-5-works", timeout.Token);
                                if (worksResponse.IsSuccessStatusCode)
                                {
                                    var works = await worksResponse.Content
                                        .ReadFromJsonAsync<List<TopWorkReportDto>>(timeout.Token);
                                    if (works is { Count: 5 })
                                        return;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception) when (!timeout.IsCancellationRequested)
            {
                await Task.Delay(1000, timeout.Token);
                continue;
            }

            await Task.Delay(1000, timeout.Token);
        }

        throw new TimeoutException("Импорт данных не завершился за отведённое время");
    }

    /// <summary>
    /// Освободить ресурсы оркестратора Aspire.
    /// </summary>
    /// <returns>Задача освобождения ресурсов.</returns>
    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
            await _app.DisposeAsync();
        _cts.Cancel();
        _cts.Dispose();
    }
}