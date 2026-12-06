using CoffeeRoasting.AcceptanceTests.Support;
using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

public sealed class UiRoastDriver(IPage page) : IRoastDriver
{

    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat, string? beanName)
    {
        await OpenRoastsOf(roaster);

        await page.GetByLabel("Duration").FillAsync(RoastDurationFormat.Format(duration));
        await page.GetByLabel("Heat").FillAsync(heat.ToString());

        if (beanName is not null)
        {
            await page.GetByLabel("Bean").SelectOptionAsync(new SelectOptionValue { Label = beanName });
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Add roast" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster)
    {
        await OpenRoastsOf(roaster);

        var rows = page.GetByRole(AriaRole.Row)
                       .Filter(new() { Has = page.GetByRole(AriaRole.Cell) });

        var roasts = new List<RoastDetails>();
        for (var row = 0; row < await rows.CountAsync(); row++)
        {
            var cells = rows.Nth(row).GetByRole(AriaRole.Cell);
            var beanName = await cells.Nth(2).InnerTextAsync();
            roasts.Add(new RoastDetails(
                RoastDurationFormat.Parse(await cells.Nth(0).InnerTextAsync()),
                int.Parse(await cells.Nth(1).InnerTextAsync()),
                RoastedAt: null,
                BeanName: string.IsNullOrEmpty(beanName) ? null : beanName));
        }

        return roasts;
    }

    private async Task OpenRoastsOf(RoasterContext roaster) =>
        await page.GotoAsync(
            $"{FrontendUrl.Get()}/roasters/{roaster.Id}/roasts",
            new() { WaitUntil = WaitUntilState.NetworkIdle });
}
