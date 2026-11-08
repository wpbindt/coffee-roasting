public enum AcceptanceTestTargetValue
{
    Ui,
    Backend,
    NoIo,
}

public static class AcceptanceTestTarget {
    public static AcceptanceTestTargetValue Get()
    {
        var rawTarget = Environment.GetEnvironmentVariable("ACCEPTANCE_TEST_TARGET");
        switch (rawTarget)
        {
            case "ui": return AcceptanceTestTargetValue.Ui;
            case "backend": return AcceptanceTestTargetValue.Backend;
            case "no-io": return AcceptanceTestTargetValue.NoIo;
            default: throw new Exception();
        }
    }
}
