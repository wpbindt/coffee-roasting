using Microsoft.AspNetCore.Mvc.Testing;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Owns the HTTP client the backend scenarios talk through. One client for the
/// whole run, handed to each scenario — the mirror image of how
/// <see cref="BrowserHooks"/> treats the browser.
///
/// Both backend targets use the same client type and the same driver; they
/// differ only in what sits behind it. <c>backend</c> talks to a server the
/// developer started, over a real socket. <c>no-io</c> hosts the application
/// in memory, so the full request pipeline still runs with nothing to start.
/// </summary>
[Binding]
public sealed class BackendHooks(IObjectContainer container)
{
    private static WebApplicationFactory<Program>? _inMemoryBackend;
    private static HttpClient? _backend;

    private static AcceptanceTestTarget Target => AcceptanceTestTargetResolver.Current;

    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("BACKEND_URL") ?? "http://localhost:5080";

    [BeforeTestRun]
    public static void CreateClient()
    {
        switch (Target)
        {
            case AcceptanceTestTarget.Backend:
                _backend = new HttpClient { BaseAddress = new Uri(BaseUrl) };
                break;
            case AcceptanceTestTarget.NoIo:
                _inMemoryBackend = new WebApplicationFactory<Program>();
                _backend = _inMemoryBackend.CreateClient();
                break;
        }
    }

    [BeforeScenario]
    public void ProvideClient()
    {
        if (_backend is null)
        {
            throw new InvalidOperationException(
                $"No HTTP client was created for target {Target}.");
        }

        container.RegisterInstanceAs(_backend);
    }

    [AfterTestRun]
    public static void DisposeClient()
    {
        _backend?.Dispose();
        _inMemoryBackend?.Dispose();
    }
}
