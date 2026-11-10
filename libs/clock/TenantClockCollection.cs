using System.Collections.Concurrent;

public class TenantClockCollection<TTenant> where TTenant : notnull
{
    private ConcurrentDictionary<TTenant, FixeddClock> clocks;

    public TenantClockCollection()
    {
        clocks = new ConcurrentDictionary<TTenant, FixeddClock>();
    }

    public FixeddClock GetClock(TTenant tenantId)
    {
        return clocks.GetOrAdd(tenantId, new FixeddClock());
    }
}
