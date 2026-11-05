using CoffeeRoasting.AcceptanceTests.Backend;
using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Owns the typed API client the backend scenarios talk through. One client for
/// the whole run, handed to each scenario — the mirror image of how
/// <see cref="BrowserHooks"/> treats the browser.
///
/// Both backend targets use the same client and the same driver; they differ
/// only in what sits behind it. <c>backend</c> talks to a server the developer
/// started, over a real socket. <c>no-io</c> hosts the application in memory,
/// so the full request pipeline still runs with nothing to start.
/// </summary>
[Binding]
public sealed class BackendHooks(IObjectContainer container)
{
    private static WebApplicationFactory<Program>? _inMemoryBackend;
    private static HttpClient? _transport;
    private static BackendApiClient? _api;

    private static AcceptanceTestTarget Target => AcceptanceTestTargetResolver.Current;

    private static bool TargetsBackend =>
        Target is AcceptanceTestTarget.Backend or AcceptanceTestTarget.NoIo;

    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("BACKEND_URL") ?? "http://localhost:5080";

    [BeforeTestRun]
    public static void CreateApiClient()
    {
        _transport = Target switch
        {
            AcceptanceTestTarget.Backend => new HttpClient { BaseAddress = new Uri(BaseUrl) },
            AcceptanceTestTarget.NoIo => CreateInMemoryTransport(),
            _ => null,
        };

        if (_transport is not null)
        {
            _api = new BackendApiClient(_transport.BaseAddress!.ToString(), _transport);
        }
    }

    private static HttpClient CreateInMemoryTransport()
    {
        _inMemoryBackend = new WebApplicationFactory<Program>();
        return _inMemoryBackend.CreateClient();
    }

    [BeforeScenario]
    public void ProvideApiClient()
    {
        if (!TargetsBackend)
        {
            return;
        }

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
