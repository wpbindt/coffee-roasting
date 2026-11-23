using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Repository;
using CoffeeRoasting.Server;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Domain.Handlers;

public sealed record AddRoaster(string Name) : IRequest<AddRoasterResponse>;
public sealed record AddRoasterResponse(Guid Id, string Name) : IResponse;


public sealed class AddRoasterHandler(
    IRoasterData data,
    IUnitOfWork<EFUoWAdapter<Guid>, Guid> uow
) : IRequestHandler<AddRoaster, AddRoasterResponse>
{
    public async Task<AddRoasterResponse> Handle(AddRoaster request, CancellationToken cancellationToken)
    {
        var roaster = new Roaster(Guid.NewGuid(), request.Name);
        data.Roasters.Add(roaster);
        await uow.Commit(cancellationToken);
        return new AddRoasterResponse(roaster.Id, roaster.Name);
    }
}


public sealed record RoasterDTO(Guid Id, string Name);
public sealed record GetRoastersResponse(List<RoasterDTO> Roasters) : IResponse;
public sealed record GetRoasters() : IRequest<GetRoastersResponse>;

public sealed class GetRoastersHandler(
    IRoasterData data
) : IRequestHandler<GetRoasters, GetRoastersResponse>
{
    public async Task<GetRoastersResponse> Handle(GetRoasters request, CancellationToken cancellationToken)
    {
            var rawRoasters = await data.Roasters
                .AsNoTracking()
                .Select(roaster => new RoasterDTO(roaster.Id, roaster.Name))
                .ToListAsync(cancellationToken);
            return new GetRoastersResponse(rawRoasters);
    }
}