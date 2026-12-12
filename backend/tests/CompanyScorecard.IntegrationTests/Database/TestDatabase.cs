using CompanyScorecard.DbSetup;
using CompanyScorecard.SharedKernel;
using CompanyScorecard.SharedKernel.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>
/// A fresh PostgreSQL 18 per run, set up by the same code as a real database (DbSetup), plus a probe
/// table. The app role may only read identity.organization, so a refused write there proves a missing
/// privilege, not isolation; the probe table is protected by the same helper with full privileges.
/// </summary>
public sealed class TestDatabase : IAsyncLifetime
{
    public static readonly Guid OrganizationA = Guid.CreateVersion7();
    public static readonly Guid OrganizationB = Guid.CreateVersion7();
    public const string NameA = "Örnek Kurum A";
    public const string NameB = "Örnek Kurum B";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18-alpine").Build();

    /// <summary>A superuser: Row-Level Security does not apply to it.</summary>
    public string AdminConnection => _container.GetConnectionString();

    public string OwnerConnection => ConnectionFor("scorecard_owner", "owner-test-only");

    /// <summary>What the API connects with.</summary>
    public string AppConnection => ConnectionFor(TenantIsolation.AppRole, "app-test-only");

    public DatabaseSetup Setup => new(AdminConnection, OwnerConnection, AppConnection);

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        await Setup.RunAsync();
        await Setup.AddOrganizationAsync(OrganizationA, NameA);
        await Setup.AddOrganizationAsync(OrganizationB, NameB);
        await ExecuteAsAdminAsync($"""
            CREATE SCHEMA probe;
            CREATE TABLE probe.record (id uuid PRIMARY KEY, organization_id uuid NOT NULL, name text NOT NULL);
            {TenantIsolation.Sql("probe", "record", "organization_id", "SELECT, INSERT, UPDATE, DELETE")}
            """);
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();

    public async Task ExecuteAsAdminAsync(string sql)
    {
        await using var admin = NpgsqlDataSource.Create(AdminConnection);
        await using var command = admin.CreateCommand(sql);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>Adds a probe record directly, past both layers.</summary>
    public async Task<Guid> AddRecordAsync(Guid organizationId, string name)
    {
        var id = Guid.CreateVersion7();
        await ExecuteAsAdminAsync($"INSERT INTO probe.record VALUES ('{id}', '{organizationId}', '{name}')");
        return id;
    }

    /// <summary>The record as it is in the table, read on a separate connection; null when it is gone.</summary>
    public async Task<(Guid OrganizationId, string Name)?> FindRecordAsync(Guid id)
    {
        await using var admin = NpgsqlDataSource.Create(AdminConnection);
        await using var command = admin.CreateCommand("SELECT organization_id, name FROM probe.record WHERE id = $1");
        command.Parameters.AddWithValue(id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? (reader.GetGuid(0), reader.GetString(1)) : null;
    }

    private string ConnectionFor(string user, string password) =>
        new NpgsqlConnectionStringBuilder(AdminConnection) { Username = user, Password = password }.ConnectionString;
}

internal sealed class Record
{
    public Guid Id { get; set; }

    public Guid OrganizationId { get; set; }

    public string Name { get; set; } = "";
}

internal sealed class FixedOrganization(Guid? organizationId) : ICurrentOrganization
{
    public Guid? OrganizationId => organizationId;
}

internal sealed class ProbeDbContext(DbContextOptions<ProbeDbContext> options, ICurrentOrganization organization)
    : TenantDbContext(options, organization)
{
    public DbSet<Record> Records => Set<Record>();

    public static ProbeDbContext For(string connectionString, Guid? organizationId) => new(
        new DbContextOptionsBuilder<ProbeDbContext>().UseNpgsql(connectionString).Options,
        new FixedOrganization(organizationId));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Record>().ToTable("record", "probe").Property(r => r.Id).ValueGeneratedNever();
        OwnedByTenant<Record>(modelBuilder, r => r.OrganizationId);
    }
}
