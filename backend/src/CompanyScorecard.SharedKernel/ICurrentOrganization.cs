namespace CompanyScorecard.SharedKernel;

/// <summary>The tenant this unit of work runs for. Null means no tenant: nothing is readable.</summary>
public interface ICurrentOrganization
{
    Guid? OrganizationId { get; }
}
