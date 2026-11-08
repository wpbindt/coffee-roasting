using CoffeeRoasting.AcceptanceTests.Backend;
using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public sealed class RoastDriver(BackendApiClient api)
{
    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat) =>
        await api.AddRoastAsync(roaster.Id, new NewRoast { Duration = duration, Heat = heat });

    public async Task<IReadOnlyCollection<RoastResponse>> RoastsOf(RoasterContext roaster) =>
        (await api.GetRoastsAsync(roaster.Id)).ToList();
}
