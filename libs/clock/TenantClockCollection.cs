using System.Collections.Concurrent;

public class TenantClockCollection<TTenant> where TTenant : notnull
{
    private FixeddClock clocks;

    public TenantClockCollection()
    {
        clocks = new FixeddClock();
    }

    public FixeddClock GetClock(TTenant tenantId)
    {
        return clocks;
    }
}
