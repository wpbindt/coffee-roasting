using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server.Communication;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

public sealed class BackendRoastDriver(IServiceCommunicator<Guid> backend) : IRoastDriver
{
    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat, BeanContext bean)
    {
        try
        {
            await backend.Send(roaster.Id, new AddRoast(duration, heat, bean.Id), CancellationToken.None);
        }
        catch (RequestRejected refused)
        {
            throw new RoastRejected(refused.Message);
        }
    }

    public async Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster)
    {
        var beanNames = (await backend.Send(roaster.Id, new GetBeans(), CancellationToken.None)).Beans
            .ToDictionary(bean => bean.Id, bean => bean.Name);

        return (await backend.Send(roaster.Id, new GetRoasts(), CancellationToken.None)).Roasts
            .Select(roast => new RoastDetails(
                roast.Duration,
                roast.Heat,
                roast.RoastedAt,
                beanNames[roast.BeanId]))
            .ToList();
    }
}
