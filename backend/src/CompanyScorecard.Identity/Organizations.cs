using CompanyScorecard.Identity.Contracts;
using CompanyScorecard.Identity.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CompanyScorecard.Identity;

internal sealed class Organizations(IdentityDbContext db) : IOrganizations
{
    public Task<OrganizationInfo?> FindCurrentAsync(CancellationToken cancellationToken) =>
        db.InTenantTransactionAsync(
            ct => db.Organizations
                .Select(o => new OrganizationInfo(o.Name, o.TimeZoneId))
                .SingleOrDefaultAsync(ct),
            cancellationToken);
}
