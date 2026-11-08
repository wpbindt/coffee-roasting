using CoffeeRoasting.AcceptanceTests.Backend;
using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

[Binding]
public sealed class BackendHooks(IObjectContainer container)
{
    private static WebApplicationFactory<Program>? _inMemoryBackend;
    private static HttpClient? _transport;
    private static BackendApiClient? _api;

    private static AcceptanceTestTarget Target => AcceptanceTestTargetResolver.Current;

    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("BACKEND_URL") ?? "http://localhost:5080";

    [BeforeTestRun]
    public static void CreateApiClient()
    {
        _transport = Target switch
        {
            AcceptanceTestTarget.NoIo => CreateInMemoryTransport(),
            _ => new HttpClient { BaseAddress = new Uri(BaseUrl) },
        };

        _api = new BackendApiClient(_transport.BaseAddress!.ToString(), _transport);
    }

    private static HttpClient CreateInMemoryTransport()
    {
        _inMemoryBackend = new WebApplicationFactory<Program>();
        return _inMemoryBackend.CreateClient();
    }

    [BeforeScenario]
    public void ProvideApiClient()
    {
        if (_api is null)
        {
            throw new InvalidOperationException(
                $"No API client was created for target {Target}.");
        }

        container.RegisterInstanceAs(_api);
    }

    [AfterTestRun]
    public static void DisposeApiClient()
    {
        _transport?.Dispose();
        _inMemoryBackend?.Dispose();
    }
}
