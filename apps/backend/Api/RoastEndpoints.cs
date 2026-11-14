using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Api;

public static class RoastEndpoints
{
    public static void MapRoasts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasts", async (IRoastData roasts) =>
            await roasts.Roasts
                .Select(roast => new RoastResponse(roast.Id, roast.Duration, roast.Heat, roast.RoastedAt))
                .ToListAsync())
           .WithName("GetRoasts")
           .RequiresRoaster();

        app.MapPost("/roasts", async (NewRoast newRoast, IRoastData roasts, IClock clock) =>
        {
            var handler = new AddRoastHandler(clock, roasts);
            var response = await handler.Handle(new AddRoast(newRoast.Duration, newRoast.Heat));
        })
        .WithName("AddRoast")
        .RequiresRoaster();
    }
}

public sealed record NewRoast(TimeSpan Duration, int Heat);

public sealed record RoastResponse(int Id, TimeSpan Duration, int Heat, DateTimeOffset RoastedAt);
