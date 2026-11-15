using CoffeeRoasting.Backend.Domain.Handlers;
using CoffeeRoasting.Clock;

namespace CoffeeRoasting.Backend.Api;

public static class FakeEndpoints
{
    public static void MapClock(this IEndpointRouteBuilder app)
    {
        app.MapPut("/fake/clock", async (NewTime time, IClock clock) =>
            await ((FixeddClock) clock).SetTime(time.Time))
           .ExcludeFromDescription();
    }
}

public sealed record NewTime(DateTimeOffset Time);
