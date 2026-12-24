using System.Collections.Immutable;
using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Steps.Beans;

public interface IBeansDriver
{
    Task<ImmutableList<BeanDetails>> GetBeans(RoasterContext roaster);

    Task AddBean(RoasterContext roaster, BeanContext bean);
}

public sealed record BeanDetails(string Name, string? Variety, string? Process, string? Origin);
