using CompanyScorecard.Identity;
using CompanyScorecard.SharedKernel.Persistence;
using Npgsql;

namespace CompanyScorecard.DbSetup;

/// <summary>
/// Creates the two roles and the schema. The administrator's connection is used here only; the owner runs
/// migrations; the API gets the app connection alone (docs/security.md, AuthN / AuthZ). Safe to rerun.
/// </summary>
public sealed class DatabaseSetup(string adminConnection, string ownerConnection, string appConnection)
{
    private const string RoleAttributes =
        "LOGIN NOSUPERUSER NOBYPASSRLS NOCREATEROLE NOCREATEDB NOREPLICATION NOINHERIT";

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var owner = new NpgsqlConnectionStringBuilder(ownerConnection);
        var app = new NpgsqlConnectionStringBuilder(appConnection);
        if (app.Username != TenantIsolation.AppRole || owner.Username == app.Username)
        {
            throw new InvalidOperationException(
                $"The app connection must use the role {TenantIsolation.AppRole}, and the owner a different one.");
        }

        var admin = NpgsqlDataSource.Create(adminConnection);
        await using (admin.ConfigureAwait(false))
        {
            await CreateRoleAsync(admin, owner, cancellationToken).ConfigureAwait(false);
            await CreateRoleAsync(admin, app, cancellationToken).ConfigureAwait(false);
            await ExecuteFormattedAsync(
                admin, "GRANT CREATE ON DATABASE %I TO %I", [owner.Database!, owner.Username!], cancellationToken)
                .ConfigureAwait(false);
        }

        await IdentityModule.MigrateAsync(ownerConnection, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The owner is bound by the policy too (FORCE), so the insert runs in the organization's context.</summary>
    public async Task AddOrganizationAsync(
        Guid id, string name, string timeZoneId = "Europe/Istanbul", CancellationToken cancellationToken = default)
    {
        var owner = NpgsqlDataSource.Create(ownerConnection);
        await using (owner.ConfigureAwait(false))
        {
            var command = owner.CreateCommand($"""
                WITH context AS MATERIALIZED (SELECT set_config('{TenantIsolation.Setting}', @id::text, true) AS id)
                INSERT INTO identity.organization (id, name, time_zone_id)
                SELECT context.id::uuid, @name, @time_zone_id FROM context
                ON CONFLICT (id) DO NOTHING
                """);
            await using (command.ConfigureAwait(false))
            {
                command.Parameters.AddWithValue("id", id);
                command.Parameters.AddWithValue("name", name);
                command.Parameters.AddWithValue("time_zone_id", timeZoneId);
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task CreateRoleAsync(
        NpgsqlDataSource admin, NpgsqlConnectionStringBuilder role, CancellationToken cancellationToken)
    {
        var find = admin.CreateCommand("SELECT count(*) FROM pg_roles WHERE rolname = $1");
        await using (find.ConfigureAwait(false))
        {
            find.Parameters.AddWithValue(role.Username!);
            var exists = (long)(await find.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))! > 0;
            await ExecuteFormattedAsync(
                admin, $"{(exists ? "ALTER" : "CREATE")} ROLE %I {RoleAttributes} PASSWORD %L",
                [role.Username!, role.Password!], cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Role statements take no parameters; the server's format() quotes the values instead.</summary>
    private static async Task ExecuteFormattedAsync(
        NpgsqlDataSource admin, string template, string[] values, CancellationToken cancellationToken)
    {
        var format = admin.CreateCommand("SELECT format($1, VARIADIC $2::text[])");
        await using (format.ConfigureAwait(false))
        {
            format.Parameters.AddWithValue(template);
            format.Parameters.AddWithValue(values);
            var statement = (string)(await format.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))!;
            var command = admin.CreateCommand(statement);
            await using (command.ConfigureAwait(false))
            {
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
