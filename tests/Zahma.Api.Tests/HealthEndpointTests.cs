using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Zahma.Api.Tests;

public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_returns_ok_with_service_identity()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<HealthPayload>();

        Assert.NotNull(payload);
        Assert.Equal("ok", payload!.Status);
        Assert.Equal("zahma-api", payload.Service);
        Assert.False(string.IsNullOrWhiteSpace(payload.Version));
        Assert.True(payload.UtcTime > DateTimeOffset.UtcNow.AddMinutes(-5));
    }

    private sealed record HealthPayload(string Status, string Service, string Version, DateTimeOffset UtcTime);
}
