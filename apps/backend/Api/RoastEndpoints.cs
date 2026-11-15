using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class RoastEndpoints
{
    public static void MapRoasts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasts", async (GetRoastsHandler handler, CancellationToken cancellationToken) =>
            {
                var response = await handler.Handle(new GetRoasts(), cancellationToken);
                return response.Roasts;
            }
        ).WithName("GetRoasts")
         .RequiresRoaster();

        app.MapPost("/roasts", async (NewRoast newRoast, AddRoastHandler handler, CancellationToken cancellationToken) =>
        {
            var response = await handler.Handle(new AddRoast(newRoast.Duration, newRoast.Heat), cancellationToken);
        })
        .WithName("AddRoast")
        .RequiresRoaster();
    }
}

public sealed record NewRoast(TimeSpan Duration, int Heat);
