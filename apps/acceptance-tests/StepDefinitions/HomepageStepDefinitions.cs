using Microsoft.Playwright;
using Reqnroll;
using Xunit;

namespace CoffeeRoasting.AcceptanceTests.StepDefinitions;

[Binding]
public sealed class HomepageStepDefinitions
{
    /// <summary>Where the frontend is served while the acceptance tests run.</summary>
    private static string BaseUrl =>
        Environment.GetEnvironmentVariable("FRONTEND_URL") ?? "http://localhost:4200";

    private readonly IPage _page;

    public HomepageStepDefinitions(IPage page) => _page = page;

    [Given("I am on the homepage")]
    public async Task GivenIAmOnTheHomepageAsync() => await _page.GotoAsync(BaseUrl);

    [Then("there is exactly one link to {string}")]
    public async Task ThenThereIsExactlyOneLinkToAsync(string url)
    {
        var count = await _page.Locator($"a[href=\"{url}\"]").CountAsync();
        Assert.True(count == 1, $"expected exactly one link to {url}, but found {count}");
    }
}
