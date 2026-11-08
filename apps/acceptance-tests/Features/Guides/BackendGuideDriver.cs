using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

public sealed class BackendGuideDriver(BackendApiClient api) : IGuideDriver
{
    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var guide = await api.GetGuideAsync();
        return string.IsNullOrEmpty(guide.Url) ? 0 : 1;
    }
}
