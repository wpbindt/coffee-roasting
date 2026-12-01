using System.Collections.Immutable;
using CoffeeRoasting.AcceptanceTests.Support;

namespace CoffeeRoasting.AcceptanceTests.Features.Beans;

public interface IBeansDriver
{
    Task<ImmutableList<string>> GetBeans(RoasterContext roaster);

    Task AddBean(RoasterContext roaster, string beanName);
}
