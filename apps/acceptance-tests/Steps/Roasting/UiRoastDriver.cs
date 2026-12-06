using CoffeeRoasting.AcceptanceTests.Support;
using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

public sealed class UiRoastDriver(IPage page) : IRoastDriver
{

    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat, BeanContext bean)
    {
        await OpenRoastsOf(roaster);

        await page.GetByLabel("Add roast").ClickAsync();
        await page.GetByLabel("Duration").FillAsync(RoastDurationFormat.Format(duration));
        await page.GetByLabel("Heat").FillAsync(heat.ToString());
        await page.GetByLabel("Bean").SelectOptionAsync(new SelectOptionValue { Label = bean.Name });
        await page.GetByRole(AriaRole.Button, new() { Name = "Save roast" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByRole(AriaRole.Cell, new() { Name = bean.Name }).First.WaitForAsync();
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
            roasts.Add(new RoastDetails(
                RoastDurationFormat.Parse(await cells.Nth(0).InnerTextAsync()),
                int.Parse(await cells.Nth(1).InnerTextAsync()),
                RoastedAt: null,
                BeanName: await cells.Nth(2).InnerTextAsync()));
        }

        return roasts;
    }

    private async Task OpenRoastsOf(RoasterContext roaster)
    {
        await page.GotoAsync(
            $"{FrontendUrl.Get()}",
            new() { WaitUntil = WaitUntilState.NetworkIdle });

        var roasterSelector = page.GetByRole(AriaRole.Combobox, new() { Name = "Roaster" });
        await roasterSelector.SelectOptionAsync(roaster.Id.ToString());
        var roastsLink = page.GetByRole(AriaRole.Link, new() { Name = "Roasts page" });

        // The page names the bean each roast used, so both requests have to land
        // before it is worth reading.
        var roastsLoaded = page.WaitForResponseAsync(response => response.Url.Contains("GetRoasts"));
        var beansLoaded = page.WaitForResponseAsync(response => response.Url.Contains("GetBeans"));
        await roastsLink.ClickAsync();
        await Task.WhenAll(roastsLoaded, beansLoaded);

        await page.GetByLabel("Add roast").WaitForAsync();
    }
}
