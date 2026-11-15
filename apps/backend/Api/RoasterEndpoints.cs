using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace CoffeeRoasting.Backend.Api;

public static class RoasterEndpoints
{
    public static void MapRoasters(this IEndpointRouteBuilder app)
    {
        app.MapGet("/roasters", async (IRoasterData data, CancellationToken cancellationToken) =>
            {
                var handler = new GetRoastersHandler(data, cancellationToken);
                var response = await handler.Handle(new GetRoasters());
                return response.Roasters;
            }
        ).WithName("GetRoasters");

        app.MapPost("/roasters", async (
            NewRoaster newRoaster,
            IRoasterData data,
            CancellationToken cancellationToken,
            IUnitOfWork uow
            ) =>
        {
            var handler = new AddRoasterHandler(data, cancellationToken, uow);

            var response = await handler.Handle(new AddRoaster(newRoaster.Name));

            return TypedResults.Created((string?)null, new RoasterResponse(response.Id, response.Name));
        })
        .WithName("AddRoaster");
    }
}

public sealed record NewRoaster(string Name);

public sealed record RoasterResponse(Guid Id, string Name);
