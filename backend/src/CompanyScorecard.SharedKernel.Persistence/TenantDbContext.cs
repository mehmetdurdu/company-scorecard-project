using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CompanyScorecard.SharedKernel.Persistence;

/// <summary>
/// Base of every module's DbContext and the application layer of tenant isolation (ADR 0002). It holds
/// on its own, without Row-Level Security: reads are filtered, writes are checked in SaveChanges and
/// carry the organization in their WHERE.
/// </summary>
public abstract class TenantDbContext(DbContextOptions options, ICurrentOrganization currentOrganization)
    : DbContext(options)
{
    private const string OrganizationProperty = "Tenant:OrganizationProperty";

    /// <summary>Read by the query filters on every query; a captured value would stick to the cached model.</summary>
    public Guid? OrganizationId => currentOrganization.OrganizationId;

    /// <summary>
    /// The only way modules read and write: outside a tenant transaction the database shows no rows.
    /// </summary>
    public async Task<T> InTenantTransactionAsync<T>(
        Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        var transaction = await Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var result = await work(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return result;
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RejectForeignWrites();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        RejectForeignWrites();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        optionsBuilder.AddInterceptors(TenantTransactionInterceptor.Instance).UseSnakeCaseNamingConvention();
    }

    /// <summary>Declares the entity as tenant data. SaveChanges refuses entities that were not declared.</summary>
    protected void OwnedByTenant<TEntity>(ModelBuilder modelBuilder, Expression<Func<TEntity, Guid>> organizationId)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(organizationId);
        var name = ((MemberExpression)organizationId.Body).Member.Name;
        var entity = modelBuilder.Entity<TEntity>();
        entity.HasAnnotation(OrganizationProperty, name);
        entity.HasQueryFilter(e => EF.Property<Guid>(e, name) == OrganizationId);

        // UPDATE and DELETE then match on the organization too: another tenant's key paired with this
        // tenant's id hits no row and throws. A key is in the WHERE already.
        if (!entity.Metadata.FindProperty(name)!.IsPrimaryKey())
        {
            entity.Property(name).IsConcurrencyToken();
        }
    }

    private void RejectForeignWrites()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && !IsOwnWrite(entry))
            {
                throw new InvalidOperationException(
                    $"{entry.Metadata.DisplayName()} does not belong to the current organization.");
            }
        }
    }

    private bool IsOwnWrite(EntityEntry entry)
    {
        if (OrganizationId is not { } current || entry.Metadata.FindAnnotation(OrganizationProperty)?.Value is not string name)
        {
            return false;
        }

        var property = entry.Property(name);
        return Equals(property.CurrentValue, current)
            && (entry.State == EntityState.Added || Equals(property.OriginalValue, current));
    }
}
