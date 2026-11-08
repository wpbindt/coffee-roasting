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
                .Select(roast => new RoastResponse(roast.Id, roast.Duration, roast.Heat))
                .ToListAsync())
           .WithName("GetRoasts")
           .RequiresRoaster();

        app.MapPost("/roasts", async (NewRoast newRoast, IRoastData roasts) =>
        {
            roasts.Roasts.Add(new Roast(newRoast.Duration, newRoast.Heat));
            await roasts.SaveChangesAsync();
        })
        .WithName("AddRoast")
        .RequiresRoaster();
    }
}

public sealed record NewRoast(TimeSpan Duration, int Heat);

public sealed record RoastResponse(int Id, TimeSpan Duration, int Heat);
