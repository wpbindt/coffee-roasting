using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Api;

public static class RoastEndpoints
{
    public static void MapRoasts(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetRoasts", async (GetRoasts request, RequestDispatcher dispatcher, IServiceProvider scope, CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName("GetRoasts")
         .RequiresRoaster();

        app.MapPost("/AddRoast", async (AddRoast request, RequestDispatcher dispatcher, IServiceProvider scope, CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName("AddRoast")
         .RequiresRoaster();
    }
}
