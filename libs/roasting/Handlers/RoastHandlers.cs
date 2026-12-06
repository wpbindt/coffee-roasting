using CoffeeRoasting.Clock;
using CoffeeRoasting.Repository;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Roasting.Handlers;

public sealed record AddRoastResponse() : IResponse;
public sealed record AddRoast(TimeSpan Duration, int Heat, Guid? BeanId) : IRequest<AddRoastResponse>;


public sealed class AddRoastHandler(
    IClock clock, 
    IRepository<Guid, Roast> roasts, 
    IRepository<Guid, Bean> beans, 
    IUnitOfWork<Guid> uow
) : IRequestHandler<AddRoast, AddRoastResponse>
{
    public async Task<AddRoastResponse> Handle(AddRoast request, CancellationToken cancellationToken)
    {
            await EnsureBeanIsKnown(request.BeanId);
            var roastedAt = await clock.Now();
            roasts.Add(new Roast(Guid.NewGuid(), request.Duration, request.Heat, roastedAt, request.BeanId));
            await uow.Commit(cancellationToken);
            return new AddRoastResponse();
    }

    // The repository is scoped to the roaster, so another roaster's bean is simply unknown.
    private async Task EnsureBeanIsKnown(Guid? beanId)
    {
        if (beanId is null) return;

        try
        {
            await beans.Get(beanId.Value);
        }
        catch (UnknownEntity)
        {
            throw new ArgumentException(
                "A roast must use a bean you have saved.", nameof(AddRoast.BeanId));
        }
    }
}


public sealed record RoastDTO(Guid Id, TimeSpan Duration, int Heat, DateTimeOffset RoastedAt, Guid? BeanId);
public sealed record GetRoastsResponse(List<RoastDTO> Roasts) : IResponse;
public sealed record GetRoasts() : IRequest<GetRoastsResponse>;

public sealed class GetRoastsHandler(IRepository<Guid, Roast> roasts) : IRequestHandler<GetRoasts, GetRoastsResponse>
{
    public async Task<GetRoastsResponse> Handle(GetRoasts request, CancellationToken cancellationToken)
    {
            var rawRoasts = await roasts.All();
            return new GetRoastsResponse(
                rawRoasts.Select(roast => new RoastDTO(roast.Id, roast.Duration, roast.Heat, roast.RoastedAt, roast.BeanId)).ToList());
    }
}
