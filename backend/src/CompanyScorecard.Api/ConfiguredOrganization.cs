using CompanyScorecard.SharedKernel;

namespace CompanyScorecard.Api;

/// <summary>
/// Stands in for sign-in until the identity spec replaces it (spec 0001). The organization comes from
/// server configuration, never from the request, and only in the environments listed here: any other
/// environment name, unknown ones included, has no organization. Missing or malformed counts as none.
/// </summary>
internal sealed class ConfiguredOrganization(IConfiguration configuration, IHostEnvironment environment)
    : ICurrentOrganization
{
    public const string Key = "Tenancy:OrganizationId";

    private static readonly string[] s_allowedEnvironments = ["Development", "Testing"];

    public Guid? OrganizationId { get; } =
        s_allowedEnvironments.Contains(environment.EnvironmentName, StringComparer.OrdinalIgnoreCase)
        && Guid.TryParse(configuration[Key], out var id)
            ? id
            : null;
}
