using CoffeeRoasting.AcceptanceTests.Backend;

namespace CoffeeRoasting.AcceptanceTests.Features.Roasters;

/// <summary>
/// Reaches roasters through the backend's typed API client. Generated at build
/// time from the OpenAPI document the backend emits, so the routes and payload
/// shapes are checked by the compiler.
/// </summary>
public sealed class RoasterDriver(BackendApiClient api)
{
    public async Task AddRoaster(string name) =>
        await api.AddRoasterAsync(new NewRoaster { Name = name });

    /// <summary>
    /// Counts by name rather than totalling, because roasters are the tenancy
    /// boundary: a scenario may only assert on the ones it created itself.
    /// </summary>
    public async Task<int> CountRoastersNamed(string name) =>
        (await api.GetRoastersAsync()).Count(roaster => roaster.Name == name);
}
