using Reqnroll;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasting;

public sealed record RoastDuration(TimeSpan Value);

public static class RoastDurationFormat
{
    public static TimeSpan Parse(string raw)
    {
        var parts = raw.Trim().Split(':');
        return new TimeSpan(0, 0, int.Parse(parts[0]), int.Parse(parts[1]));
    }

    public static string Format(TimeSpan duration) => $@"{duration:mm\:ss}";
}

[Binding]
public sealed class RoastDurationTransforms
{
    [StepArgumentTransformation]
    public RoastDuration ToRoastDuration(string raw) => new(RoastDurationFormat.Parse(raw));
}
