using System.Net.Http.Json;
using CompanyScorecard.IntegrationTests.Database;

namespace CompanyScorecard.IntegrationTests.Api;

/// <summary>AC-5: naming organization B anywhere in the request still returns A.</summary>
public class RequestCannotChooseOrganizationTests(TestDatabase database)
{
    private static readonly string[] s_names =
        ["organizationId", "organization_id", "orgId", "org_id", "tenant", "Tenancy:OrganizationId", "Tenancy__OrganizationId"];

    [Theory]
    [InlineData("address")]
    [InlineData("headers")]
    [InlineData("cookies")]
    [InlineData("body")]
    public async Task Organization_in_the_request_is_ignored(string place)
    {
        var b = TestDatabase.OrganizationB.ToString();
        var pairs = s_names.Select(n => $"{Uri.EscapeDataString(n)}={b}").ToList();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/scorecard");
        switch (place)
        {
            case "address":
                request.RequestUri = new Uri($"/api/scorecard?{string.Join('&', pairs)}", UriKind.Relative);
                break;
            case "headers":
                foreach (var name in s_names.Where(n => !n.Contains(':', StringComparison.Ordinal)))
                {
                    request.Headers.Add(name, b);
                    request.Headers.Add($"X-{name}", b);
                }

                break;
            case "cookies":
                request.Headers.Add("Cookie", string.Join("; ", pairs));
                break;
            default:
                request.Content = JsonContent.Create(s_names.ToDictionary(n => n, _ => b));
                break;
        }

        await using var api = new ApiHost(database.AppConnection, TestDatabase.OrganizationA.ToString());
        var (status, body) = await api.SendAsync(request);

        Assert.Equal(200, status);
        Assert.Equal(TestDatabase.NameA, body.GetProperty("organizationName").GetString());
    }
}
