using CompanyScorecard.Identity.Domain;
using CompanyScorecard.SharedKernel;
using CompanyScorecard.SharedKernel.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CompanyScorecard.Identity.Persistence;

internal sealed class IdentityDbContext(
    DbContextOptions<IdentityDbContext> options, ICurrentOrganization currentOrganization)
    : TenantDbContext(options, currentOrganization)
{
    public const string Schema = "identity";

    public DbSet<Organization> Organizations => Set<Organization>();

    public static DbContextOptions<IdentityDbContext> Options(string connectionString) =>
        new DbContextOptionsBuilder<IdentityDbContext>()
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", Schema))
            .Options;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Organization>(organization =>
        {
            organization.ToTable("organization");
            organization.Property(o => o.Id).ValueGeneratedNever();
            organization.Property(o => o.Name).HasMaxLength(200);
            organization.Property(o => o.TimeZoneId).HasMaxLength(64);
        });
        OwnedByTenant<Organization>(modelBuilder, o => o.Id);
    }
}

/// <summary>Migrations run without a tenant.</summary>
internal sealed class NoOrganization : ICurrentOrganization
{
    public Guid? OrganizationId => null;
}

/// <summary>Used by dotnet-ef only, to generate migrations; it never connects.</summary>
internal sealed class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    public IdentityDbContext CreateDbContext(string[] args) =>
        new(IdentityDbContext.Options("Host=design-time-only"), new NoOrganization());
}
