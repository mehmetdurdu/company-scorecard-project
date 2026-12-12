namespace CompanyScorecard.Identity.Contracts;

/// <summary>What other modules may know about the current organization.</summary>
public sealed record OrganizationInfo(string Name, string TimeZoneId);

public interface IOrganizations
{
    /// <summary>The current organization; null when there is no context or it is not registered.</summary>
    Task<OrganizationInfo?> FindCurrentAsync(CancellationToken cancellationToken);
}
