using System.Text.Json;
using CompanyScorecard.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace CompanyScorecard.IntegrationTests.Api;

/// <summary>The real API with a fixed clock: 12.12.2026, noon in Istanbul unless a test says otherwise.</summary>
internal sealed class ApiHost(string connectionString, string? organizationId, string environment = "Testing", string now = "2026-12-12T09:00:00Z")
    : WebApplicationFactory<ScorecardResponse>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("ConnectionStrings:App", connectionString);
        builder.UseSetting(ConfiguredOrganization.Key, organizationId);
        builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(new FakeTimeProvider(
            DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture))));
    }

    public async Task<(int Status, JsonElement Body)> SendAsync(HttpRequestMessage? request = null)
    {
        using var client = CreateClient();
        using var message = request ?? new HttpRequestMessage(HttpMethod.Get, "/api/scorecard");
        using var response = await client.SendAsync(message, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        return ((int)response.StatusCode, JsonDocument.Parse(body).RootElement);
    }
}
