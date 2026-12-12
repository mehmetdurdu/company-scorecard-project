using CompanyScorecard.IntegrationTests.Database;

namespace CompanyScorecard.IntegrationTests.Api;

/// <summary>AC-3: an unexpected failure discloses nothing, in Development too.</summary>
public class ErrorResponseTests
{
    [Theory]
    [InlineData("Testing")]
    [InlineData("Development")]
    public async Task Database_failure_returns_a_code_without_internals(string environment)
    {
        const string unreachable = "Host=127.0.0.1;Port=1;Database=secret_db;Username=secret_user;Password=secret_pw;Timeout=2";
        await using var api = new ApiHost(unreachable, TestDatabase.OrganizationA.ToString(), environment);

        var (status, body) = await api.SendAsync();

        Assert.Equal(500, status);
        Assert.Equal("unexpected_error", body.GetProperty("code").GetString());
        Assert.Equal(
            ["code", "status", "title", "traceId", "type"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.DoesNotContain("secret", body.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain("Npgsql", body.GetRawText(), StringComparison.Ordinal);
    }
}
