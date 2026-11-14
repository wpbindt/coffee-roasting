using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Backend.RequestHandler;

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
