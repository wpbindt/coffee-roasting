using System.Collections.Immutable;
using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server.Communication;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

public sealed class BackendBeansDriver(IServiceCommunicator<Guid> backend) : IBeansDriver
{
    public async Task<ImmutableList<BeanDetails>> GetBeans(RoasterContext roaster)
    {
        return (await backend.Send(roaster.Id, new GetBeans(), CancellationToken.None)).Beans
            .Select(bean => new BeanDetails(bean.Name, bean.Variety, bean.Process, bean.Origin))
            .ToImmutableList();
    }

    public async Task AddBean(RoasterContext roaster, BeanContext bean)
    {
        bean.Id = (await backend.Send(
            roaster.Id,
            new AddBean(bean.Name, bean.Variety, bean.Process, bean.Origin),
            CancellationToken.None)).Id;
    }
}
