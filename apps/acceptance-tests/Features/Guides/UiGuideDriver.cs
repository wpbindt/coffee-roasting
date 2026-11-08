using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

public sealed class UiGuideDriver(IPage page) : IGuideDriver
{
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";

    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        await page.GotoAsync(BaseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });

        return await page
            .GetByRole(AriaRole.Link, new() { Name = "Guide to coffee roasting" })
            .CountAsync();
    }
}
