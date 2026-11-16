using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class GuideEndpoints
{
    public static void MapGuides(this IEndpointRouteBuilder app)
    {
        app.MapPost("/GetGuide", async (GetGuide request, GetGuideHandler handler, CancellationToken cancellationToken) =>
            {
                return await handler.Handle(request, cancellationToken);
            }
        ).WithName("GetGuide");
    }
}
