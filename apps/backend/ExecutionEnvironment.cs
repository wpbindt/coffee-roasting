public enum ExecutionEnvironmentValue
{
    Local,
    InMemory,
}

public static class ExecutionEnvironment {
    public static ExecutionEnvironmentValue Get()
    {
        var rawEnvironment = Environment.GetEnvironmentVariable("EXECUTION_ENVIRONMENT");
        switch (rawEnvironment)
        {
            case "in_memory": return ExecutionEnvironmentValue.InMemory;
            case "local": return ExecutionEnvironmentValue.Local;
            default: throw new Exception();
        }
    }
}
