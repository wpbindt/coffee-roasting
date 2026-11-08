using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace CoffeeRoasting.AcceptanceTests.Support;

[Binding]
public sealed class BrowserHooks(IObjectContainer container)
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private IBrowserContext? _browserContext;

    private static bool TargetsUi => AcceptanceTestTargetResolver.Current == AcceptanceTestTarget.Ui;

    [BeforeTestRun]
    public static async Task LaunchBrowser()
    {
        if (!TargetsUi)
        {
            return;
        }

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync();
    }

    [BeforeScenario]
    public async Task OpenPage()
    {
        if (!TargetsUi)
        {
            return;
        }

        _browserContext = await _browser!.NewContextAsync();
        container.RegisterInstanceAs(await _browserContext.NewPageAsync());
    }

    [AfterScenario]
    public async Task ClosePage()
    {
        if (_browserContext is not null)
        {
            await _browserContext.CloseAsync();
        }
    }

    [AfterTestRun]
    public static async Task CloseBrowser()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}
