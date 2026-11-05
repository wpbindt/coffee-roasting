using CoffeeRoasting.AcceptanceTests.Backend;

public class RoasterDriver(BackendApiClient api)
{
    public async Task<int> CountRoasters()
    {
        
        return (await api.GetRoastersAsync()).Count;
    }
}