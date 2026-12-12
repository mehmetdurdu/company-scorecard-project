using CompanyScorecard.SharedKernel.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static CompanyScorecard.IntegrationTests.Database.TestDatabase;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>AC-6, the database layer alone: the app role's connection with the application filter out of the way.</summary>
public class DatabaseIsolationTests(TestDatabase database)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Organization_is_read_only_in_its_own_context_even_without_the_query_filter()
    {
        Assert.Equal([NameA], await OrganizationNamesAsync(OrganizationA));
        Assert.Equal([NameB], await OrganizationNamesAsync(OrganizationB));
        Assert.Empty(await OrganizationNamesAsync(null));
    }

    [Fact]
    public async Task Reads_ignoring_the_query_filter_return_own_records_only()
    {
        var own = await database.AddRecordAsync(OrganizationA, "a");
        var foreign = await database.AddRecordAsync(OrganizationB, "b");
        await using var db = ProbeDbContext.For(database.AppConnection, OrganizationA);

        var ids = await db.InTenantTransactionAsync(
            ct => db.Records.IgnoreQueryFilters().Select(r => r.Id).ToListAsync(ct), Token);

        Assert.Contains(own, ids);
        Assert.DoesNotContain(foreign, ids);
    }

    [Fact]
    public async Task Without_a_context_nothing_is_visible()
    {
        await database.AddRecordAsync(OrganizationA, "a");

        Assert.Equal(0, await ExecuteAsync(null, "SELECT count(*) FROM probe.record"));
        Assert.Equal(0, await ExecuteAsync(null, "SELECT count(*) FROM identity.organization"));
    }

    [Fact]
    public async Task Own_record_can_be_added_and_changed()
    {
        var id = Guid.CreateVersion7();

        await ExecuteAsync(OrganizationA, $"INSERT INTO probe.record VALUES ('{id}', '{OrganizationA}', 'new')");
        await ExecuteAsync(OrganizationA, $"UPDATE probe.record SET name = 'changed' WHERE id = '{id}'");

        Assert.Equal((OrganizationA, "changed"), await database.FindRecordAsync(id));
    }

    [Theory]
    [InlineData("UPDATE probe.record SET name = 'stolen' WHERE id = '{0}' RETURNING 1")]
    [InlineData("DELETE FROM probe.record WHERE id = '{0}' RETURNING 1")]
    public async Task Foreign_record_cannot_be_changed_or_deleted(string statement)
    {
        ArgumentNullException.ThrowIfNull(statement);
        var foreign = await database.AddRecordAsync(OrganizationB, "b");

        var affected = await ExecuteAsync(
            OrganizationA, statement.Replace("{0}", foreign.ToString(), StringComparison.Ordinal));

        Assert.Null(affected);
        Assert.Equal((OrganizationB, "b"), await database.FindRecordAsync(foreign));
    }

    [Fact]
    public async Task Record_cannot_be_added_for_or_moved_to_another_organization()
    {
        var own = await database.AddRecordAsync(OrganizationA, "a");
        var added = Guid.CreateVersion7();

        await AssertRejectedByPolicyAsync($"INSERT INTO probe.record VALUES ('{added}', '{OrganizationB}', 'x')");
        await AssertRejectedByPolicyAsync(
            $"UPDATE probe.record SET organization_id = '{OrganizationB}' WHERE id = '{own}'");

        Assert.Null(await database.FindRecordAsync(added));
        Assert.Equal((OrganizationA, "a"), await database.FindRecordAsync(own));
    }

    /// <summary>A missing privilege has the same SQLSTATE (42501); the message tells them apart.</summary>
    private async Task AssertRejectedByPolicyAsync(string sql)
    {
        var error = await Assert.ThrowsAsync<PostgresException>(() => ExecuteAsync(OrganizationA, sql));
        Assert.Contains("row-level security policy", error.MessageText, StringComparison.Ordinal);
    }

    private async Task<List<string>> OrganizationNamesAsync(Guid? context)
    {
        await using var connection = new NpgsqlConnection(database.AppConnection);
        await connection.OpenAsync(Token);
        await using var transaction = await BeginAsync(connection, context);
        await using var command = new NpgsqlCommand("SELECT name FROM identity.organization", connection, transaction);
        await using var reader = await command.ExecuteReaderAsync(Token);
        var names = new List<string>();
        while (await reader.ReadAsync(Token))
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private async Task<long?> ExecuteAsync(Guid? context, string sql)
    {
        await using var connection = new NpgsqlConnection(database.AppConnection);
        await connection.OpenAsync(Token);
        await using var transaction = await BeginAsync(connection, context);
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        var result = await command.ExecuteScalarAsync(Token);
        await transaction.CommitAsync(Token);
        return result is null ? null : Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static async Task<NpgsqlTransaction> BeginAsync(NpgsqlConnection connection, Guid? context)
    {
        var transaction = await connection.BeginTransactionAsync(Token);
        if (context is not null)
        {
            await using var command = new NpgsqlCommand(
                $"SELECT set_config('{TenantIsolation.Setting}', '{context}', true)", connection, transaction);
            await command.ExecuteNonQueryAsync(Token);
        }

        return transaction;
    }
}
