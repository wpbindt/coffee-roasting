using CoffeeRoasting.AcceptanceTests.Backend;
using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Owns the typed API client, and provides it on <em>every</em> target.
///
/// <para>
/// Some capabilities have no UI and never will — creating roasters, for one —
/// so a scenario must be free to mix backend-only steps with UI steps. That is
/// only possible if the backend client exists during a browser run too. The
/// target therefore chooses the <em>transport</em>, not whether the channel
/// exists at all: <c>no-io</c> hosts the application in memory, everything else
/// talks to a running server over a socket.
/// </para>
/// </summary>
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
