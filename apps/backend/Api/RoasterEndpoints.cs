using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class RoasterEndpoints
{
    public static void MapRoasters(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetRoasters", async (GetRoasters request, GetRoastersHandler handler, CancellationToken cancellationToken) =>
            {
                return await handler.Handle(request, cancellationToken);
            }
        ).WithName("GetRoasters");

        app.MapPost("/AddRoaster", async (AddRoaster request, AddRoasterHandler handler, CancellationToken cancellationToken) =>
            {
                return await handler.Handle(request, cancellationToken);
            }
        ).WithName("AddRoaster");
    }
}
