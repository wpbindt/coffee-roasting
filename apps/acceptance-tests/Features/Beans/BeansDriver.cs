using System.Collections.Immutable;
using Azure;
using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

public sealed class BeansDriver(IServiceCommunicator<Guid> backend)
{
    public async Task<ImmutableList<int>> GetBeans(RoasterContext roaster)
    {
        return (await backend.Send(roaster.Id, new GetBeans(), CancellationToken.None)).Beans;
    }
}
