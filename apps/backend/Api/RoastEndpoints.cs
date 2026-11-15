using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using CoffeeRoasting.Clock;

namespace CoffeeRoasting.Backend.Api;

public static class RoastEndpoints
{
    public static void MapRoasts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasts", async (IRoastData roasts, CancellationToken cancellationToken) =>
            {
                var handler = new GetRoastsHandler(roasts);
                var response = await handler.Handle(new GetRoasts(), cancellationToken);
                return response.Roasts;
            }
        ).WithName("GetRoasts")
         .RequiresRoaster();

        app.MapPost("/roasts", async (NewRoast newRoast, IRoastData roasts, IClock clock, IUnitOfWork uow, CancellationToken cancellationToken) =>
        {
            var handler = new AddRoastHandler(clock, roasts, uow);
            var response = await handler.Handle(new AddRoast(newRoast.Duration, newRoast.Heat), cancellationToken);
        })
        .WithName("AddRoast")
        .RequiresRoaster();
    }
}

public sealed record NewRoast(TimeSpan Duration, int Heat);
