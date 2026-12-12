using System.Text.Json;
using CompanyScorecard.IntegrationTests.Database;

namespace CompanyScorecard.IntegrationTests.Api;

public class ScorecardEndpointTests(TestDatabase database)
{
    [Fact]
    public async Task Returns_the_registered_name_the_quarter_and_the_last_six_months()
    {
        await using var api = new ApiHost(database.AppConnection, TestDatabase.OrganizationA.ToString());

        var (status, body) = await api.SendAsync();

        Assert.Equal(200, status);
        Assert.Equal(TestDatabase.NameA, body.GetProperty("organizationName").GetString());
        Assert.Equal((2026, 4), Quarter(body));
        Assert.Equal(
            ["2026-07", "2026-08", "2026-09", "2026-10", "2026-11", "2026-12"],
            body.GetProperty("months").EnumerateArray().Select(m => m.GetString()));
    }

    [Theory]
    [InlineData("2026-12-31T20:59:00Z", 2026, 4, "2026-12")] // 23:59 in Istanbul
    [InlineData("2026-12-31T21:00:00Z", 2027, 1, "2027-01")] // 00:00 in Istanbul
    public async Task Quarter_turns_at_midnight_of_the_organization(string now, int year, int number, string lastMonth)
    {
        await using var api = new ApiHost(database.AppConnection, TestDatabase.OrganizationA.ToString(), now: now);

        var (_, body) = await api.SendAsync();

        Assert.Equal((year, number), Quarter(body));
        Assert.Equal(lastMonth, body.GetProperty("months")[5].GetString());
    }

    [Fact]
    public async Task Period_uses_the_time_zone_on_record()
    {
        var london = Guid.CreateVersion7();
        await database.Setup.AddOrganizationAsync(
            london, "Örnek Kurum Londra", "Europe/London", TestContext.Current.CancellationToken);
        await using var api = new ApiHost(database.AppConnection, london.ToString(), now: "2026-12-31T21:00:00Z");

        var (_, body) = await api.SendAsync();

        Assert.Equal((2026, 4), Quarter(body));
    }

    private static (int Year, int Number) Quarter(JsonElement body)
    {
        var quarter = body.GetProperty("quarter");
        return (quarter.GetProperty("year").GetInt32(), quarter.GetProperty("number").GetInt32());
    }
}
