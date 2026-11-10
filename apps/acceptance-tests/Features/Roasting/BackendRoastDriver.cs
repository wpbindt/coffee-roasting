using CoffeeRoasting.AcceptanceTests.Backend;
using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public sealed class BackendRoastDriver(BackendApiClient api) : IRoastDriver
{
    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat)
    {
        try
        {
            await api.AddRoastAsync(roaster.Id, new NewRoast { Duration = duration, Heat = heat });
        }
        catch (ApiException refused) when (refused.StatusCode == 400)
        {
            throw new RoastRejected(refused.Response);
        }
    }

    public async Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster) =>
        (await api.GetRoastsAsync(roaster.Id))
            .Select(roast => new RoastDetails(roast.Duration, roast.Heat, roast.RoastedAt))
            .ToList();
}
