using CompanyScorecard.SharedKernel.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static CompanyScorecard.IntegrationTests.Database.TestDatabase;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>
/// AC-6: the next user of a connection does not inherit the organization. One connection stays open all
/// along: returning it to the pool would let the driver reset it and hide a leak.
/// </summary>
public class ContextLeakTests(TestDatabase database)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task Context_ends_with_the_transaction(bool commit, bool synchronous)
    {
        var a = await database.AddRecordAsync(OrganizationA, "a");
        var b = await database.AddRecordAsync(OrganizationB, "b");
        await using var connection = new NpgsqlConnection(database.AppConnection);
        await connection.OpenAsync(Token);
        var backend = connection.ProcessID;

        var seenByA = await ReadInTransactionAsync(connection, OrganizationA, commit, synchronous);
        Assert.Contains(a, seenByA);
        Assert.DoesNotContain(b, seenByA);

        // Straight ADO.NET, past the interceptor: first outside a transaction, then in a new one.
        await AssertNoContextAsync(connection);
        await using (await connection.BeginTransactionAsync(Token))
        {
            await AssertNoContextAsync(connection);
        }

        var seenByB = await ReadInTransactionAsync(connection, OrganizationB, commit, synchronous);
        Assert.Contains(b, seenByB);
        Assert.DoesNotContain(a, seenByB);
        Assert.Equal(backend, connection.ProcessID);
    }

    private static async Task<List<Guid>> ReadInTransactionAsync(
        NpgsqlConnection connection, Guid organization, bool commit, bool synchronous)
    {
        await using var db = new ProbeDbContext(
            new DbContextOptionsBuilder<ProbeDbContext>().UseNpgsql(connection).Options,
            new FixedOrganization(organization));
        await using var transaction = synchronous
            ? db.Database.BeginTransaction()
            : await db.Database.BeginTransactionAsync(Token);
        var ids = await db.Records.IgnoreQueryFilters().Select(r => r.Id).ToListAsync(Token);
        await (commit ? transaction.CommitAsync(Token) : transaction.RollbackAsync(Token));
        return ids;
    }

    private static async Task AssertNoContextAsync(NpgsqlConnection connection)
    {
        await using var command = new NpgsqlCommand(
            $"SELECT COALESCE(current_setting('{TenantIsolation.Setting}', true), ''), (SELECT count(*) FROM probe.record)",
            connection);
        await using var reader = await command.ExecuteReaderAsync(Token);
        Assert.True(await reader.ReadAsync(Token));
        Assert.Equal("", reader.GetString(0));
        Assert.Equal(0, reader.GetInt64(1));
    }
}
