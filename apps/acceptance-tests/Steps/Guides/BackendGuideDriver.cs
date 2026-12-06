using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server.Communication;

namespace CoffeeRoasting.AcceptanceTests.Steps.Guides;

public sealed class BackendGuideDriver(IServiceCommunicator<Guid> backend) : IGuideDriver
{
    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var guide = await backend.Send(Guid.Empty, new GetGuide(), CancellationToken.None);
        return string.IsNullOrEmpty(guide.Guide.Url) ? 0 : 1;
    }
}
