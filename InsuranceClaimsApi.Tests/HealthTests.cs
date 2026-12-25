using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;


namespace InsuranceClaimsApi.Tests;

public class HealthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client;

    public HealthTests(WebApplicationFactory<Program> factory)
    {
        client = factory.CreateClient();
    }

    public async void GetHealth_Returns200_WhenAppIsRunning()
    {
        var resposne = await client.GetAsync("health");
        var body = await resposne.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, resposne.StatusCode);
        Assert.Equal("Healthy", body);
    }
}