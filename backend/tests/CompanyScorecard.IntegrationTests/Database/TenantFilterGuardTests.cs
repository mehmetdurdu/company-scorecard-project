using System.Linq.Expressions;
using System.Reflection;
using CompanyScorecard.Identity.Persistence;
using CompanyScorecard.SharedKernel;
using CompanyScorecard.SharedKernel.Persistence;
using Microsoft.EntityFrameworkCore;
using static CompanyScorecard.IntegrationTests.Database.TestDatabase;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>AC-6, the application layer on the product's own contexts; TenantTableGuardTests is its database twin.</summary>
public class TenantFilterGuardTests(TestDatabase database)
{
    // From the assemblies next to the tests, not from a list: a new module's context is found by itself.
    private static readonly Type[] s_productContexts =
    [
        .. Directory.GetFiles(AppContext.BaseDirectory, "CompanyScorecard.*.dll")
            .Select(f => Assembly.Load(Path.GetFileNameWithoutExtension(f)))
            .Where(a => a != typeof(TenantFilterGuardTests).Assembly)
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(DbContext)) && !t.IsAbstract),
    ];

    [Fact]
    public void Every_entity_of_every_module_is_filtered_by_the_organization()
    {
        Assert.Contains(typeof(IdentityDbContext), s_productContexts);
        Assert.Empty(s_productContexts.SelectMany(Violations));
    }

    [Fact]
    public void Guard_catches_an_entity_without_the_tenant_filter() => Assert.Equal(
        ["ColumnOnly", "Forgotten", "OrShared", "OtherFilter"],
        Violations(typeof(ForgetfulDbContext)).Order(StringComparer.Ordinal));

    [Fact]
    public void Guard_catches_a_context_outside_the_tenant_base() =>
        Assert.Equal([$"{nameof(PlainDbContext)} is not a {nameof(TenantDbContext)}"], Violations(typeof(PlainDbContext)));

    /// <summary>A superuser connection, so Row-Level Security cannot hide a missing filter.</summary>
    [Fact]
    public async Task Organization_table_shows_only_the_own_organization_without_row_level_security()
    {
        Assert.Equal([NameA], await NamesSeenByAsync(OrganizationA));
        Assert.Equal([NameB], await NamesSeenByAsync(OrganizationB));
        Assert.Empty(await NamesSeenByAsync(null));
    }

    private async Task<List<string>> NamesSeenByAsync(Guid? organization)
    {
        await using var db = new IdentityDbContext(
            IdentityDbContext.Options(database.AdminConnection), new FixedOrganization(organization));
        return await db.Organizations.Select(o => o.Name).ToListAsync(TestContext.Current.CancellationToken);
    }

    private static List<string> Violations(Type context)
    {
        if (!context.IsSubclassOf(typeof(TenantDbContext)))
        {
            return [$"{context.Name} is not a {nameof(TenantDbContext)}"];
        }

        var builder = (DbContextOptionsBuilder)Activator.CreateInstance(
            typeof(DbContextOptionsBuilder<>).MakeGenericType(context))!;
        using var db = (DbContext)Activator.CreateInstance(
            context, builder.UseNpgsql("Host=never-connected").Options, new FixedOrganization(null))!;
        return
        [
            .. db.Model.GetEntityTypes()
                .Where(e => e.BaseType is null && !e.IsOwned())
                .Where(e => !e.GetDeclaredQueryFilters().Any(f => RequiresCurrentOrganization(f.Expression!.Body)))
                .Select(e => e.ClrType.Name),
        ];
    }

    /// <summary>Equality with the context's organization, alone or joined to other conditions by AND only.</summary>
    private static bool RequiresCurrentOrganization(Expression filter) => filter switch
    {
        BinaryExpression { NodeType: ExpressionType.AndAlso } and =>
            RequiresCurrentOrganization(and.Left) || RequiresCurrentOrganization(and.Right),
        BinaryExpression { NodeType: ExpressionType.Equal } equal =>
            IsCurrentOrganization(equal.Left) != IsCurrentOrganization(equal.Right),
        _ => false,
    };

    private static bool IsCurrentOrganization(Expression side) =>
        side is MemberExpression { Member: { Name: nameof(TenantDbContext.OrganizationId) } member }
        && member.DeclaringType == typeof(TenantDbContext);

    private sealed class Declared { public Guid Id { get; set; } public Guid Owner { get; set; } }

    private sealed class Forgotten { public Guid Id { get; set; } }

    private sealed class OtherFilter { public Guid Id { get; set; } public bool Archived { get; set; } }

    private sealed class DeclaredAndMore { public Guid Id { get; set; } public Guid Owner { get; set; } public bool Archived { get; set; } }

    private sealed class ColumnOnly { public Guid Id { get; set; } public Guid OrganizationId { get; set; } }

    private sealed class OrShared { public Guid Id { get; set; } public Guid Owner { get; set; } public bool Shared { get; set; } }

    private sealed class PlainDbContext(DbContextOptions<PlainDbContext> options) : DbContext(options);

    private sealed class ForgetfulDbContext(DbContextOptions<ForgetfulDbContext> options, ICurrentOrganization organization)
        : TenantDbContext(options, organization)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Forgotten>();
            modelBuilder.Entity<OtherFilter>().HasQueryFilter(e => !e.Archived);
            OwnedByTenant<Declared>(modelBuilder, e => e.Owner);
            modelBuilder.Entity<DeclaredAndMore>().HasQueryFilter(e => e.Owner == OrganizationId && !e.Archived);

            // A later unnamed filter replaces the tenant filter.
            OwnedByTenant<ColumnOnly>(modelBuilder, e => e.OrganizationId);
            modelBuilder.Entity<ColumnOnly>().HasQueryFilter(e => e.OrganizationId != Guid.Empty);
            modelBuilder.Entity<OrShared>().HasQueryFilter(e => e.Owner == OrganizationId || e.Shared);
        }
    }
}
