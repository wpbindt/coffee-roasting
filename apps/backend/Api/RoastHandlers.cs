using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Clock;
using CoffeeRoasting.Server;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Api;

public sealed record AddRoastResponse() : IResponse;
public sealed record AddRoast(TimeSpan Duration, int Heat) : IRequest<AddRoastResponse>;


public sealed class AddRoastHandler(IClock clock, IRoastData roasts) : IRequestHandler<AddRoast, AddRoastResponse>
{
    public async Task<AddRoastResponse> Handle(AddRoast request)
    {
            var roastedAt = await clock.Now();
            roasts.Roasts.Add(new Roast(request.Duration, request.Heat, roastedAt));
            await roasts.SaveChangesAsync();
            return new AddRoastResponse();
    }
}


public sealed record RoastDTO(int Id, TimeSpan Duration, int Heat, DateTimeOffset RoastedAt);
public sealed record GetRoastsResponse(List<RoastDTO> Roasts) : IResponse;
public sealed record GetRoasts() : IRequest<GetRoastsResponse>;

public sealed class GetRoastsHandler(IRoastData roasts) : IRequestHandler<GetRoasts, GetRoastsResponse>
{
    public async Task<GetRoastsResponse> Handle(GetRoasts request)
    {
            var rawRoasts = await roasts.Roasts
                .Select(roast => new RoastDTO(roast.Id, roast.Duration, roast.Heat, roast.RoastedAt))
                .ToListAsync();
            return new GetRoastsResponse(rawRoasts);
    }
}
