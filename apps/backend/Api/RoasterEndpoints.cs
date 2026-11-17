using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Api;

public static class RoasterEndpoints
{
    public static void MapRoasters(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetRoasters", async (GetRoasters request, RequestDispatcher dispatcher, IServiceProvider scope, CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName("GetRoasters")
         .RequiresRoaster();

        app.MapPost("/AddRoaster", async (AddRoaster request, RequestDispatcher dispatcher, IServiceProvider scope, CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName("AddRoaster")
         .RequiresRoaster();
    }
}
