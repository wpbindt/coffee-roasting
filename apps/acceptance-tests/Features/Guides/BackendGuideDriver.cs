using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>
/// Reaches the guides through the backend's typed API client, without a
/// browser. The client is generated at build time from the OpenAPI document
/// the backend emits, so the route and the payload shape are checked by the
/// compiler.
/// </summary>
public sealed class BackendGuideDriver(BackendApiClient api) : IGuideDriver
{
    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var guide = await api.GetGuideAsync();
        return string.IsNullOrEmpty(guide.Url) ? 0 : 1;
    }
}
