using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Backend.RequestHandler;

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
