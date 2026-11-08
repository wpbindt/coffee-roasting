using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public sealed record RoastDuration(TimeSpan Value);

[Binding]
public sealed class RoastDurationTransforms
{
    [StepArgumentTransformation]
    public RoastDuration ToRoastDuration(string raw)
    {
        var parts = raw.Split(':');
        return new RoastDuration(
            new TimeSpan(0, 0, int.Parse(parts[0]), int.Parse(parts[1])));
    }
}
