using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

public sealed class RoasterDriver(BackendApiClient api)
{
    public async Task<AddRoasterResponse> AddRoaster(string name) =>
        await api.AddRoasterAsync(Guid.Empty, new AddRoaster { Name = name });

    public async Task<int> CountRoastersNamed(string name) =>
        (await api.GetRoastersAsync(Guid.Empty, new GetRoasters())).Roasters.Count(roaster => roaster.Name == name);
}
