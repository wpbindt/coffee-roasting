using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

public sealed class BackendGuideDriver(BackendApiClient api) : IGuideDriver
{
    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var guide = await api.GetGuideAsync(Guid.Empty, new GetGuide());
        return string.IsNullOrEmpty(guide.Guide.Url) ? 0 : 1;
    }
}
