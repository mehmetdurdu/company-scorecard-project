using CompanyScorecard.SharedKernel.Persistence;
using Npgsql;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>AC-6: the role the API connects with has no way around the policies.</summary>
public class AppRoleTests(TestDatabase database)
{
    [Fact]
    public async Task App_connection_uses_a_role_without_any_way_around_isolation()
    {
        Assert.Equal(TenantIsolation.AppRole, await ScalarAsync("SELECT current_user::text"));
        Assert.Equal(false, await ScalarAsync(
            "SELECT rolsuper OR rolbypassrls OR rolcreaterole OR rolcreatedb OR rolreplication FROM pg_roles WHERE rolname = current_user"));
        Assert.Equal(0L, await ScalarAsync(
            "SELECT count(*) FROM pg_auth_members WHERE member = current_user::regrole"));
        Assert.Equal(0L, await ScalarAsync(
            "SELECT count(*) FROM pg_class WHERE relowner = current_user::regrole"));
    }

    [Fact]
    public async Task App_role_only_reads_organizations()
    {
        Assert.Equal(true, await ScalarAsync("SELECT has_table_privilege('identity.organization', 'SELECT')"));
        Assert.Equal(false, await ScalarAsync(
            "SELECT has_table_privilege('identity.organization', 'INSERT, UPDATE, DELETE, TRUNCATE')"));
    }

    [Fact]
    public async Task Setup_can_run_again_without_changing_data()
    {
        await database.Setup.RunAsync(TestContext.Current.CancellationToken);
        await database.Setup.AddOrganizationAsync(
            TestDatabase.OrganizationA, "ignored", cancellationToken: TestContext.Current.CancellationToken);

        await using var admin = NpgsqlDataSource.Create(database.AdminConnection);
        await using var command = admin.CreateCommand("SELECT name FROM identity.organization WHERE id = $1");
        command.Parameters.AddWithValue(TestDatabase.OrganizationA);
        Assert.Equal(TestDatabase.NameA, await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    private async Task<object?> ScalarAsync(string sql)
    {
        await using var app = NpgsqlDataSource.Create(database.AppConnection);
        await using var command = app.CreateCommand(sql);
        return await command.ExecuteScalarAsync(TestContext.Current.CancellationToken);
    }
}
