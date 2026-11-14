using CoffeeRoasting.Backend.Domain;
using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CoffeeRoasting.Backend.Api;

public static class RoasterEndpoints
{
    public static void MapRoasters(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasters", async (IRoasterData data, CancellationToken cancellationToken) =>
            await data.Roasters
                      .AsNoTracking()
                      .Select(roaster => new RoasterResponse(roaster.Id, roaster.Name))
                      .ToListAsync(cancellationToken))
           .WithName("GetRoasters");

        app.MapPost("/roasters", async (
            NewRoaster newRoaster,
            IRoasterData data,
            CancellationToken cancellationToken) =>
        {
            var handler = new AddRoasterHandler(data, cancellationToken);

            var response = await handler.Handle(new AddRoaster(newRoaster.Name));

            return TypedResults.Created((string?)null, new RoasterResponse(response.Id, response.Name));
        })
        .WithName("AddRoaster");
    }
}

public sealed record NewRoaster(string Name);

public sealed record RoasterResponse(int Id, string Name);
