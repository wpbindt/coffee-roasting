using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

public sealed class BackendGuideDriver(IServiceCommunicator<Guid> backend) : IGuideDriver
{
    public async Task<int> CountGuidesToCoffeeRoasting()
    {
        var guide = await backend.Send(Guid.Empty, new GetGuide(), CancellationToken.None);
        return string.IsNullOrEmpty(guide.Guide.Url) ? 0 : 1;
    }
}
