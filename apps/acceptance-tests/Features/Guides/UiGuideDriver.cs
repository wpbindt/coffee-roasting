using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>Reaches the guides the way a person does: through a browser.</summary>
public sealed class UiGuideDriver(IPage page) : IGuideDriver
{
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";

    public async Task OpenHomepage() => await page.GotoAsync(BaseUrl);

    public async Task<int> CountGuidesToCoffeeRoasting() =>
        await page.GetByRole(AriaRole.Link, new() { Name = "Guide to coffee roasting" }).CountAsync();
}
