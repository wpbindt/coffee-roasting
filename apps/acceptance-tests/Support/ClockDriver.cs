using System.Net.Http.Json;

namespace CoffeeRoasting.AcceptanceTests.Support;

public sealed class ClockDriver(HttpClient backend)
{
    public async Task SetTime(RoasterContext roaster, DateTimeOffset time)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, "/fake/clock")
        {
            Content = JsonContent.Create(new { Time = time }),
        };
        request.Headers.Add("X-Roaster-Id", roaster.Id.ToString());

        var response = await backend.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}
