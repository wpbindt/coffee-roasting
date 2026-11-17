namespace CoffeeRoasting.Server;

public sealed class CurrentTenant<TTenant> where TTenant : notnull
{
    public TTenant Tenant { get; set; } = default!;
}
