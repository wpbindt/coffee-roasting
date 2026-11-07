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
            var roaster = new Roaster(newRoaster.Name);
            data.Roasters.Add(roaster);
            await data.SaveChangesAsync(cancellationToken);

            // No Location: there is no GET /roasters/{id} to point at yet.
            return TypedResults.Created((string?)null, new RoasterResponse(roaster.Id, roaster.Name));
        })
        .WithName("AddRoaster");
    }
}

public sealed record NewRoaster(string Name);

/// <summary>The wire shape, kept separate so the domain is not the contract.</summary>
public sealed record RoasterResponse(int Id, string Name);
