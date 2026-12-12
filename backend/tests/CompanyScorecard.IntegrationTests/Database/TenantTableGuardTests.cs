using CompanyScorecard.SharedKernel.Persistence;
using Npgsql;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>Catches a table someone forgets to protect: every schema is scanned, exceptions are named.</summary>
public class TenantTableGuardTests(TestDatabase database)
{
    private static readonly string[] s_notTenantData = ["identity.__ef_migrations_history"];

    [Fact]
    public async Task Every_table_is_isolated_by_exactly_the_tenant_policy()
    {
        var tables = await TablesAsync();

        Assert.Contains("identity.organization", tables.Select(t => t.Name));
        Assert.Empty(tables.Where(t => !t.Isolated).Select(t => t.Name).Except(s_notTenantData));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ALTER TABLE guard.forgotten ENABLE ROW LEVEL SECURITY, FORCE ROW LEVEL SECURITY; " +
                "CREATE POLICY tenant_isolation ON guard.forgotten USING (true) WITH CHECK (true);")]
    [InlineData("ALTER TABLE guard.forgotten ENABLE ROW LEVEL SECURITY; " +
                "CREATE POLICY tenant_isolation ON guard.forgotten " +
                "USING (organization_id = NULLIF(current_setting('app.organization_id', true), '')::uuid) " +
                "WITH CHECK (organization_id = NULLIF(current_setting('app.organization_id', true), '')::uuid);")]
    public async Task Guard_catches_a_table_that_is_not_isolated(string halfDone)
    {
        try
        {
            await database.ExecuteAsAdminAsync(
                $"CREATE SCHEMA guard; CREATE TABLE guard.forgotten (organization_id uuid); {halfDone}");

            Assert.Contains("guard.forgotten", (await TablesAsync()).Where(t => !t.Isolated).Select(t => t.Name));
        }
        finally
        {
            await database.ExecuteAsAdminAsync("DROP SCHEMA IF EXISTS guard CASCADE");
        }
    }

    private async Task<List<(string Name, bool Isolated)>> TablesAsync()
    {
        const string expected = @"^\([a-z_]+ = \(NULLIF\(current_setting\(''" + TenantIsolation.Setting
            + @"''::text, true\), ''''::text\)\)::uuid\)$";
        await using var admin = NpgsqlDataSource.Create(database.AdminConnection);
        await using var command = admin.CreateCommand($"""
            SELECT n.nspname || '.' || c.relname,
                   c.relrowsecurity AND c.relforcerowsecurity AND (
                       SELECT count(*) = 1 AND bool_and(
                           p.polpermissive AND p.polcmd = '*' AND p.polroles = ARRAY[0::oid]
                           AND pg_get_expr(p.polqual, p.polrelid) ~ '{expected}'
                           AND pg_get_expr(p.polwithcheck, p.polrelid) = pg_get_expr(p.polqual, p.polrelid))
                       FROM pg_policy p WHERE p.polrelid = c.oid)
            FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind IN ('r', 'p') AND n.nspname NOT LIKE 'pg\_%' AND n.nspname <> 'information_schema'
            """);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        var tables = new List<(string, bool)>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            tables.Add((reader.GetString(0), reader.GetBoolean(1)));
        }

        return tables;
    }
}
