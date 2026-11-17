namespace CoffeeRoasting.Server;

public static class TenantHeader
{
    public const string Name = "X-Tenant-Id";
}

public sealed class CurrentTenant<TTenant> where TTenant : notnull
{
    public TTenant Tenant { get; set; } = default!;
}
