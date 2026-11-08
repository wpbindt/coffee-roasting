namespace CoffeeRoasting.AcceptanceTests.Support;

public static class BackendUrl
{
    public static string Get() =>
        Environment.GetEnvironmentVariable("BACKEND_URL") ?? "http://localhost:5080";
}
