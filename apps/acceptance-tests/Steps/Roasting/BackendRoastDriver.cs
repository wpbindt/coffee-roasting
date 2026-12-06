using CoffeeRoasting.AcceptanceTests.Support;
using CoffeeRoasting.Roasting.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.AcceptanceTests.Steps.Roasting;

public sealed class BackendRoastDriver(IServiceCommunicator<Guid> backend) : IRoastDriver
{
    public async Task AddRoast(RoasterContext roaster, TimeSpan duration, int heat, string? beanName)
    {
        Guid? beanId = beanName is null ? null : await BeanIdOf(roaster, beanName);

        try
        {
            await backend.Send(roaster.Id, new AddRoast(duration, heat, beanId), CancellationToken.None);
        }
        catch (RequestRejected refused)
        {
            throw new RoastRejected(refused.Message);
        }
    }

    public async Task<IReadOnlyCollection<RoastDetails>> RoastsOf(RoasterContext roaster)
    {
        var beanNames = (await BeansOf(roaster)).ToDictionary(bean => bean.Id, bean => bean.Name);

        return (await backend.Send(roaster.Id, new GetRoasts(), CancellationToken.None)).Roasts
            .Select(roast => new RoastDetails(
                roast.Duration,
                roast.Heat,
                roast.RoastedAt,
                roast.BeanId is null ? null : beanNames[roast.BeanId.Value]))
            .ToList();
    }

    // A bean the roaster never saved has no id of its own, so hand the backend one it cannot know.
    private async Task<Guid> BeanIdOf(RoasterContext roaster, string beanName) =>
        (await BeansOf(roaster)).FirstOrDefault(bean => bean.Name == beanName)?.Id ?? Guid.NewGuid();

    private async Task<IReadOnlyCollection<BeanDTO>> BeansOf(RoasterContext roaster) =>
        (await backend.Send(roaster.Id, new GetBeans(), CancellationToken.None)).Beans;
}
