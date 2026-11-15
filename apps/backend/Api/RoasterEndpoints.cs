using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class RoasterEndpoints
{
    public static void MapRoasters(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasters", async (GetRoastersHandler handler, CancellationToken cancellationToken) =>
            {
                var response = await handler.Handle(new GetRoasters(), cancellationToken);
                return response.Roasters;
            }
        ).WithName("GetRoasters");

        app.MapPost("/roasters", async (
            NewRoaster newRoaster,
            AddRoasterHandler handler,
            CancellationToken cancellationToken
            ) =>
        {
            var response = await handler.Handle(new AddRoaster(newRoaster.Name), cancellationToken);

            return TypedResults.Created((string?)null, new RoasterResponse(response.Id, response.Name));
        })
        .WithName("AddRoaster");
    }
}

public sealed record NewRoaster(string Name);

public sealed record RoasterResponse(Guid Id, string Name);
