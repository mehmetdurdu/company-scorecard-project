using CompanyScorecard.Identity.Contracts;
using CompanyScorecard.SharedKernel;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyScorecard.Scorecard;

/// <summary>The scorecard's frame: whose it is and which periods it covers. No figures exist yet.</summary>
public sealed record ScorecardFrame(string OrganizationName, Quarter Quarter, IReadOnlyList<Period> Months);

public sealed class ScorecardQuery(IOrganizations organizations, TimeProvider clock)
{
    private const int MonthsShown = 6;

    /// <summary>Null when there is no current organization.</summary>
    public async Task<ScorecardFrame?> FindAsync(CancellationToken cancellationToken)
    {
        var organization = await organizations.FindCurrentAsync(cancellationToken).ConfigureAwait(false);
        if (organization is null)
        {
            return null;
        }

        var zone = TimeZoneInfo.FindSystemTimeZoneById(organization.TimeZoneId);
        var period = Period.Of(LocalDay.At(clock.GetUtcNow(), zone));
        return new ScorecardFrame(organization.Name, period.Quarter, period.LastMonths(MonthsShown));
    }
}

public static class ScorecardModule
{
    public static IServiceCollection AddScorecardModule(this IServiceCollection services) =>
        services.AddScoped<ScorecardQuery>();
}
