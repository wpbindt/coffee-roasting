using System.Net.Http.Json;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>Reaches the guides through the backend's HTTP API, without a browser.</summary>
public sealed class BackendGuideDriver(HttpClient backend) : IGuideDriver
{
    /// <summary>Arriving somewhere is a UI idea; the backend has no homepage.</summary>
    public Task OpenHomepage() => Task.CompletedTask;

    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var response = await backend.GetAsync("/guide");

        response.EnsureSuccessStatusCode();

        var guide = await response.Content.ReadFromJsonAsync<GuideResponse>();
        return guide?.Url is { Length: > 0 } ? 1 : 0;
    }

    private sealed record GuideResponse(string? Url);
}
