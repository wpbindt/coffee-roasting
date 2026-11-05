using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>
/// Owns the browser for the whole test run and hands each scenario its own
/// isolated page, so scenarios cannot leak state into one another.
/// </summary>
[Binding]
public sealed class BrowserHooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private readonly IObjectContainer _container;
    private IBrowserContext? _browserContext;

    public BrowserHooks(IObjectContainer container) => _container = container;

    [BeforeTestRun]
    public static async Task LaunchBrowserAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync();
    }

    [BeforeScenario]
    public async Task OpenPageAsync()
    {
        _browserContext = await _browser!.NewContextAsync();
        _container.RegisterInstanceAs(await _browserContext.NewPageAsync());
    }

    [AfterScenario]
    public async Task ClosePageAsync()
    {
        if (_browserContext is not null)
        {
            await _browserContext.CloseAsync();
        }
    }

    [AfterTestRun]
    public static async Task CloseBrowserAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}
