namespace CoffeeRoasting.Backend.Api;

public static class GuideEndpoints
{
    public static void MapGuides(this IEndpointRouteBuilder app) =>
        app.MapGet("/guide", () => new Guide("https://www.kaffelogic.com/pages/home-roasting"))
           .WithName("GetGuide");
}

public sealed record Guide(string Url);
