using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Owns the HTTP client the backend scenarios talk through. One client for the
/// whole run, handed to each scenario — the mirror image of how
/// <see cref="BrowserHooks"/> treats the browser. Does nothing unless the run
/// actually targets the backend.
/// </summary>
[Binding]
public sealed class BackendHooks(IObjectContainer container)
{
    private static HttpClient? _backend;

    private static bool TargetsBackend =>
        AcceptanceTestTargetResolver.Current == AcceptanceTestTarget.Backend;

    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("BACKEND_URL") ?? "http://localhost:5080";

    [BeforeTestRun]
    public static void CreateClient()
    {
        if (!TargetsBackend)
        {
            return;
        }

        _backend = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    [BeforeScenario]
    public void ProvideClient()
    {
        if (!TargetsBackend)
        {
            return;
        }

        container.RegisterInstanceAs(_backend!);
    }

    [AfterTestRun]
    public static void DisposeClient() => _backend?.Dispose();
}
