using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Backend.RequestHandler;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace CoffeeRoasting.Backend.Api;

public sealed record AddRoaster(string Name) : IRequest<AddRoasterResponse>;
public sealed record AddRoasterResponse(int Id, string Name) : IResponse;


public sealed class AddRoasterHandler(
    IRoasterData data,
    CancellationToken cancellationToken
) : IRequestHandler<AddRoaster, AddRoasterResponse>
{
    public async Task<AddRoasterResponse> Handle(AddRoaster request)
    {
        var roaster = new Roaster(request.Name);
        data.Roasters.Add(roaster);
        await data.SaveChangesAsync(cancellationToken);
        return new AddRoasterResponse(roaster.Id, roaster.Name);
    }
}


public sealed record RoasterDTO(int Id, string Name);
public sealed record GetRoastersResponse(List<RoasterDTO> Roasters) : IResponse;
public sealed record GetRoasters() : IRequest<GetRoastersResponse>;

public sealed class GetRoastersHandler(
    IRoasterData data,
    CancellationToken cancellationToken
) : IRequestHandler<GetRoasters, GetRoastersResponse>
{
    public async Task<GetRoastersResponse> Handle(GetRoasters request)
    {
            var rawRoasters = await data.Roasters
                .AsNoTracking()
                .Select(roaster => new RoasterDTO(roaster.Id, roaster.Name))
                .ToListAsync(cancellationToken);
            return new GetRoastersResponse(rawRoasters);
    }
}