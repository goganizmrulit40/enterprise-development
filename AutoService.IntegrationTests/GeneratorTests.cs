using Aspire.Hosting.Testing;
using AutoService.Contracts.Grpc.Generator;
using Grpc.Core;
using Grpc.Net.Client;

namespace AutoService.IntegrationTests;

/// <summary>
/// Интеграционные тесты сервиса генерации данных.
/// </summary>
/// <param name="fixture">Общая фикстура Aspire, поднимающая приложение.</param>
[Collection("Aspire integration")]
public class GeneratorTests(AspireAppFixture fixture)
{
    /// <summary>
    /// Тест: генератор отдаёт запрошенное количество сущностей потоком.
    /// </summary>
    /// <returns>Задача выполнения асинхронного теста.</returns>
    [Fact]
    public async Task Generate_WhenRequested_StreamsRequestedCount()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));

        var httpClient = fixture.App.CreateHttpClient("generator", "https");

        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        using var channel = GrpcChannel.ForAddress(
            httpClient.BaseAddress!,
            new GrpcChannelOptions { HttpHandler = handler });

        var client = new GeneratorService.GeneratorServiceClient(channel);

        using var call = client.Generate(
            new GenerateRequest { Kind = EntityKind.Client, Count = 3 },
            cancellationToken: cts.Token);

        var entities = new List<GeneratedEntity>();
        await foreach (var entity in call.ResponseStream.ReadAllAsync(cts.Token))
        {
            entities.Add(entity);
        }

        Assert.Equal(3, entities.Count);
        Assert.Equal([1, 2, 3], entities.Select(entity => entity.Sequence).ToArray());
        Assert.All(entities, entity => Assert.False(string.IsNullOrWhiteSpace(entity.Client.FullName)));
        Assert.All(entities, entity => Assert.False(string.IsNullOrWhiteSpace(entity.Client.Phone)));
    }
}