using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>Reaches the guides the way a person does: through a browser.</summary>
public sealed class UiGuideDriver(IPage page) : IGuideDriver
{
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";

    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        // Where the guides live, and getting there, are details of this
        // transport. The page fetches its content, so wait for it to settle.
        await page.GotoAsync(BaseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });

        return await page
            .GetByRole(AriaRole.Link, new() { Name = "Guide to coffee roasting" })
            .CountAsync();
    }
}
