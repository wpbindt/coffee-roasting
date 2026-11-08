using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

public sealed class RoasterDriver(BackendApiClient api)
{
    public async Task<RoasterResponse> AddRoaster(string name) =>
        await api.AddRoasterAsync(new NewRoaster { Name = name });

    public async Task<int> CountRoastersNamed(string name) =>
        (await api.GetRoastersAsync()).Count(roaster => roaster.Name == name);
}
