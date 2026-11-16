using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class RoastEndpoints
{
    public static void MapRoasts(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetRoasts", async (GetRoasts request, GetRoastsHandler handler, CancellationToken cancellationToken) =>
            {
                return await handler.Handle(request, cancellationToken);
            }
        ).WithName("GetRoasts")
         .RequiresRoaster();

        app.MapPost("/AddRoast", async (AddRoast request, AddRoastHandler handler, CancellationToken cancellationToken) =>
            {
                return await handler.Handle(request, cancellationToken);
            }
        ).WithName("AddRoast")
         .RequiresRoaster();
    }
}
