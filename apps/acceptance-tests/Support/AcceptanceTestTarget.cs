namespace CoffeeRoasting.AcceptanceTests.Support;

/// <summary>How the acceptance tests reach the application under test.</summary>
public enum AcceptanceTestTarget
{
    /// <summary>Drive a real browser against the frontend.</summary>
    Ui,

    /// <summary>Drive the backend over HTTP, without a browser.</summary>
    Backend,

    /// <summary>
    /// Drive the backend hosted in memory: same pipeline, no socket and
    /// nothing for the developer to start.
    /// </summary>
    NoIo,
}

public static class AcceptanceTestTargetResolver
{
    public const string EnvironmentVariableName = "ACCEPTANCE_TEST_TARGET";

    private static readonly IReadOnlyDictionary<string, AcceptanceTestTarget> Targets =
        new Dictionary<string, AcceptanceTestTarget>(StringComparer.Ordinal)
        {
            ["ui"] = AcceptanceTestTarget.Ui,
            ["backend"] = AcceptanceTestTarget.Backend,
            ["no-io"] = AcceptanceTestTarget.NoIo,
        };

    private static string Supported => string.Join(", ", Targets.Keys);

    public static AcceptanceTestTarget Current =>
        Resolve(Environment.GetEnvironmentVariable(EnvironmentVariableName));

    public static AcceptanceTestTarget Resolve(string? value)
    {
        if (value is null)
        {
            throw new InvalidOperationException(
                $"{EnvironmentVariableName} is not set. Set it to one of: {Supported}.");
        }

        return Targets.TryGetValue(value, out var target)
            ? target
            : throw new InvalidOperationException(
                $"{EnvironmentVariableName} was \"{value}\", which is not a supported target. Use one of: {Supported}.");
    }
}
