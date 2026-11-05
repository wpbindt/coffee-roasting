namespace CoffeeRoasting.AcceptanceTests.Features.Guides;

/// <summary>
/// How the guide scenarios reach the application. One implementation per
/// target; both live next to this file so they change together.
/// </summary>
public interface IGuideDriver
{
    /// <summary>How many guides to coffee roasting the application offers.</summary>
    Task<int> CountGuidesToCoffeeRoasting();
}
