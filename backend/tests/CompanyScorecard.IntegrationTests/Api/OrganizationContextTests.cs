using System.Text.Json;
using CompanyScorecard.IntegrationTests.Database;

namespace CompanyScorecard.IntegrationTests.Api;

/// <summary>AC-4: no organization, whatever the reason, gives one and the same answer.</summary>
public class OrganizationContextTests(TestDatabase database)
{
    private const string A = "A";

    [Theory]
    [InlineData(null, "Testing")]
    [InlineData("", "Testing")]
    [InlineData("not-a-uuid", "Testing")]
    [InlineData("11111111-1111-1111-1111-111111111111", "Testing")]
    [InlineData(A, "Production")]
    [InlineData(A, "Staging")]
    [InlineData(A, "Live")]
    public async Task Without_an_organization_the_answer_is_the_same_refusal(string? configured, string environment)
    {
        var organizationId = configured == A ? TestDatabase.OrganizationA.ToString() : configured;
        await using var api = new ApiHost(database.AppConnection, organizationId, environment);

        var (status, body) = await api.SendAsync();

        Assert.Equal(403, status);
        var fields = body.EnumerateObject().Where(p => p.Name != "traceId").ToDictionary(p => p.Name, p => p.Value.ToString());
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["type"] = "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                ["title"] = "No organization is available.",
                ["status"] = "403",
                ["code"] = "organization_unavailable",
            },
            fields);
    }

    [Theory]
    [InlineData("Testing")]
    [InlineData("Development")]
    public async Task Registered_organization_is_served_in_the_allowed_environments(string environment)
    {
        await using var api = new ApiHost(database.AppConnection, TestDatabase.OrganizationA.ToString(), environment);

        var (status, body) = await api.SendAsync();

        Assert.Equal(200, status);
        Assert.Equal(JsonValueKind.String, body.GetProperty("organizationName").ValueKind);
    }
}
