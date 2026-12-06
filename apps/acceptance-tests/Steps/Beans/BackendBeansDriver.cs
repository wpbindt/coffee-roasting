using System.Collections.Immutable;
using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

public sealed class BackendBeansDriver(IServiceCommunicator<Guid> backend) : IBeansDriver
{
    public async Task<ImmutableList<string>> GetBeans(RoasterContext roaster)
    {
        return (await backend.Send(roaster.Id, new GetBeans(), CancellationToken.None)).Beans
            .Select(bean => bean.Name)
            .ToImmutableList();
    }

    public async Task AddBean(RoasterContext roaster, string beanName)
    {
        await backend.Send(roaster.Id, new AddBean(beanName), CancellationToken.None);
    }
}
