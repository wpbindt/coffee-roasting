using System.Collections.Immutable;
using CoffeeRoasting.AcceptanceTests.Support;
using Microsoft.Playwright;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

public sealed class UiBeansDriver(IPage page) : IBeansDriver
{
  public async Task AddBean(RoasterContext roaster, BeanContext bean)
  {
    await GoToBeansPage(roaster);
    await page.GetByLabel("Add bean").ClickAsync();
    await Fill("Bean name", bean.Name);
    await Fill("Variety", bean.Variety);
    await Fill("Process", bean.Process);
    await Fill("Origin", bean.Origin);
    var saveButton = page.GetByRole(AriaRole.Button, new () { Name = "Save bean" });
    await saveButton.ClickAsync();
    await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    await page.GetByRole(AriaRole.Cell, new () { Name = bean.Name }).First.WaitForAsync();
  }

  public async Task<ImmutableList<BeanDetails>> GetBeans(RoasterContext roaster)
  {
    await GoToBeansPage(roaster);

    var rows = page.GetByRole(AriaRole.Row)
                   .Filter(new () { Has = page.GetByRole(AriaRole.Cell) });

    var beans = new List<BeanDetails>();
    for (var row = 0; row < await rows.CountAsync(); row++)
    {
            var cells = rows.Nth(row).GetByRole(AriaRole.Cell);
            beans.Add(new BeanDetails(
                await cells.Nth(0).InnerTextAsync(),
                await cells.Nth(1).InnerTextAsync(),
                await cells.Nth(2).InnerTextAsync(),
                await cells.Nth(3).InnerTextAsync()
            ));

    }
    return beans.ToImmutableList();
  }

  private async Task Fill(string field, string? value)
  {
    if (value is null) return;

    await page.GetByRole(AriaRole.Textbox, new () { Name = field }).FillAsync(value);
  }

  private async Task GoToBeansPage(RoasterContext roaster)
    {
        await page.GotoAsync(
            $"{FrontendUrl.Get()}",
            new () { WaitUntil = WaitUntilState.NetworkIdle }
        );

        var roasterSelector = page.GetByRole(AriaRole.Combobox, new() { Name = "Roaster" });
        await roasterSelector.SelectOptionAsync(roaster.Id.ToString());
        var beansLink = page.GetByRole(AriaRole.Link, new() { Name = "Beans page" });
        await page.RunAndWaitForResponseAsync(
            async () => await beansLink.ClickAsync(),
            response => response.Url.Contains("GetBeans"));
        await page.GetByLabel("Add bean").WaitForAsync();
    }
}
