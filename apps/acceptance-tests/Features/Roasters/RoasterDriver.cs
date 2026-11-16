using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

public sealed class RoasterDriver(BackendApiClient api)
{
    public async Task<AddRoasterResponse> AddRoaster(string name) =>
        await api.AddRoasterAsync(new AddRoaster { Name = name });

    public async Task<int> CountRoastersNamed(string name) =>
        (await api.GetRoastersAsync(new GetRoasters())).Roasters.Count(roaster => roaster.Name == name);
}
