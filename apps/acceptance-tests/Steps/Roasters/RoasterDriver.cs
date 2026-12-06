using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server.Communication;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasters;

public sealed class RoasterDriver(IServiceCommunicator<Guid> backend)
{
    public async Task<AddRoasterResponse> AddRoaster(string name) =>
        await backend.Send(Guid.Empty, new AddRoaster(name), CancellationToken.None);

    public async Task<int> CountRoastersNamed(string name) =>
        (await backend.Send(Guid.Empty, new GetRoasters(), CancellationToken.None))
            .Roasters.Count(roaster => roaster.Name == name);
}
