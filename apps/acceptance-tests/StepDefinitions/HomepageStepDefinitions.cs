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

    [Then("I can find a guide to coffee roasting")]
    public async Task ThenICanFindAGuideToCoffeeRoasting()
    {
        var count = await _page.GetByRole(AriaRole.Link, new () { Name = "Guide to coffee roasting"}).CountAsync();
        Assert.True(count == 1, $"expected to find exactly one guide to coffee roasting, but found {count}");
    }
}
