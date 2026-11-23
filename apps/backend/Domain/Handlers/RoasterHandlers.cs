using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Repository;
using CoffeeRoasting.Server;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Domain.Handlers;

public sealed record AddRoaster(string Name) : IRequest<AddRoasterResponse>;
public sealed record AddRoasterResponse(Guid Id, string Name) : IResponse;


public sealed class AddRoasterHandler(
    IRepository<Guid, Roaster> roasters,
    IUnitOfWork<Guid> uow
) : IRequestHandler<AddRoaster, AddRoasterResponse>
{
    public async Task<AddRoasterResponse> Handle(AddRoaster request, CancellationToken cancellationToken)
    {
        var roaster = new Roaster(Guid.NewGuid(), request.Name);
        roasters.Add(roaster);
        await uow.Commit(cancellationToken);
        return new AddRoasterResponse(roaster.Id, roaster.Name);
    }
}


public sealed record RoasterDTO(Guid Id, string Name);
public sealed record GetRoastersResponse(List<RoasterDTO> Roasters) : IResponse;
public sealed record GetRoasters() : IRequest<GetRoastersResponse>;

public sealed class GetRoastersHandler(
    IRepository<Guid, Roaster> roasters
) : IRequestHandler<GetRoasters, GetRoastersResponse>
{
    public async Task<GetRoastersResponse> Handle(GetRoasters request, CancellationToken cancellationToken)
    {
            var rawRoasters = await roasters.All();
            return new GetRoastersResponse(
                rawRoasters.Select(roaster => new RoasterDTO(roaster.Id, roaster.Name)).ToList());
    }
}