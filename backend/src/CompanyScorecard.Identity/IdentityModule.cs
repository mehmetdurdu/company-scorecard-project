using CompanyScorecard.Identity.Contracts;
using CompanyScorecard.Identity.Persistence;
using CompanyScorecard.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyScorecard.Identity;

public static class IdentityModule
{
    /// <summary>The host registers <see cref="ICurrentOrganization"/>.</summary>
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, string connectionString)
    {
        services.AddScoped(provider => new IdentityDbContext(
            IdentityDbContext.Options(connectionString), provider.GetRequiredService<ICurrentOrganization>()));
        return services.AddScoped<IOrganizations, Organizations>();
    }

    /// <summary>Runs with the owner's connection, never the API's (backend/tools/CompanyScorecard.DbSetup).</summary>
    public static async Task MigrateAsync(string ownerConnectionString, CancellationToken cancellationToken)
    {
        var db = new IdentityDbContext(IdentityDbContext.Options(ownerConnectionString), new NoOrganization());
        await using (db.ConfigureAwait(false))
        {
            await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
