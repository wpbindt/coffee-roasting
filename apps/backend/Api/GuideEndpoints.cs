using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Server;

namespace CoffeeRoasting.Backend.Api;

public static class GuideEndpoints
{
    public static void MapGuides(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetGuide", async (GetGuide request, RequestDispatcher dispatcher, IServiceProvider scope, CancellationToken cancellationToken) =>
            {
                return await dispatcher.Dispatch(scope, request, cancellationToken);
            }
        ).WithName("GetGuide")
         .RequiresRoaster();
    }
}
