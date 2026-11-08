using CoffeeRoasting.AcceptanceTests.Support;
using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

public sealed class UiGuideDriver(IPage page) : IGuideDriver
{

    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        await page.GotoAsync(FrontendUrl.Get(), new() { WaitUntil = WaitUntilState.NetworkIdle });

        return await page
            .GetByRole(AriaRole.Link, new() { Name = "Guide to coffee roasting" })
            .CountAsync();
    }
}
