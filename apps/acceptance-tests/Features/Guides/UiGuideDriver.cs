using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>Reaches the guides the way a person does: through a browser.</summary>
public sealed class UiGuideDriver(IPage page) : IGuideDriver
{
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";

    /// <summary>
    /// The homepage fetches its content from the backend, so "I am on the
    /// homepage" means the page has finished loading, not just that navigation
    /// returned.
    /// </summary>
    public async Task OpenHomepage() =>
        await page.GotoAsync(BaseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });

    public async Task<int> CountGuidesToCoffeeRoasting() =>
        await page.GetByRole(AriaRole.Link, new() { Name = "Guide to coffee roasting" }).CountAsync();
}
