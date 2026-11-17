using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public sealed class BackendRoastDriver(IServiceCommunicator<Guid> backend) : IRoastDriver
{
    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat)
    {
        try
        {
            await backend.Send(roaster.Id, new AddRoast(duration, heat), CancellationToken.None);
        }
        catch (RequestRejected refused)
        {
            throw new RoastRejected(refused.Message);
        }
    }

    public async Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster) =>
        (await backend.Send(roaster.Id, new GetRoasts(), CancellationToken.None)).Roasts
            .Select(roast => new RoastDetails(roast.Duration, roast.Heat, roast.RoastedAt))
            .ToList();
}
