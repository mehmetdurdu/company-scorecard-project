using CompanyScorecard.Scorecard;
using CompanyScorecard.SharedKernel;

namespace CompanyScorecard.Api;

/// <summary>Months are "YYYY-MM".</summary>
internal sealed record ScorecardResponse(string OrganizationName, Quarter Quarter, IReadOnlyList<string> Months);

internal static class ScorecardEndpoint
{
    /// <summary>One code for every reason there is no organization: the reason is not disclosed.</summary>
    public const string NoOrganization = "organization_unavailable";

    public static void MapScorecard(this IEndpointRouteBuilder routes) => routes.MapGet("/api/scorecard", GetAsync);

    private static async Task<IResult> GetAsync(ScorecardQuery query, CancellationToken cancellationToken) =>
        await query.FindAsync(cancellationToken) is { } frame
            ? Results.Ok(new ScorecardResponse(
                frame.OrganizationName, frame.Quarter, [.. frame.Months.Select(m => $"{m.Year:D4}-{m.Month:D2}")]))
            : Results.Problem(
                title: "No organization is available.",
                statusCode: StatusCodes.Status403Forbidden,
                extensions: new Dictionary<string, object?> { ["code"] = NoOrganization });
}
