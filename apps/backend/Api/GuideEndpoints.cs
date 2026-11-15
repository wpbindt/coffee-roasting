using CoffeeRoasting.Backend.Domain.Handlers;

namespace CoffeeRoasting.Backend.Api;

public static class GuideEndpoints
{
    public static void MapGuides(this IEndpointRouteBuilder app)
    {
        app.MapGet("/guide", async (GetGuideHandler handler, CancellationToken cancellationToken) =>
            {
                var response = await handler.Handle(new GetGuide(), cancellationToken);
                return response.Guide;
            }
        ).WithName("GetGuide");
    }
}
