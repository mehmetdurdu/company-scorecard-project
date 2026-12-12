using Microsoft.EntityFrameworkCore.Migrations;

namespace CompanyScorecard.SharedKernel.Persistence;

/// <summary>The database layer of tenant isolation: Row-Level Security (ADR 0002).</summary>
public static class TenantIsolation
{
    /// <summary>The role the API connects with. It owns nothing and cannot bypass the policies.</summary>
    public const string AppRole = "scorecard_app";

    /// <summary>Set per transaction by <see cref="TenantTransactionInterceptor"/>.</summary>
    public const string Setting = "app.organization_id";

    public const string PolicyName = "tenant_isolation";

    /// <summary>
    /// Turns isolation on for a tenant table and grants the app role only the privileges it needs.
    /// Every migration that creates a tenant table calls this. Arguments are code, never input.
    /// </summary>
    public static void EnableTenantIsolation(
        this MigrationBuilder migrationBuilder, string schema, string table, string organizationColumn, string privileges)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.Sql(Sql(schema, table, organizationColumn, privileges));
    }

    /// <summary>
    /// No setting, or the empty string a finished transaction leaves behind, gives NULL: no row matches.
    /// FORCE binds the table owner too.
    /// </summary>
    public static string Sql(string schema, string table, string organizationColumn, string privileges)
    {
        var condition = $"{organizationColumn} = NULLIF(current_setting('{Setting}', true), '')::uuid";
        return $"""
            ALTER TABLE {schema}.{table} ENABLE ROW LEVEL SECURITY;
            ALTER TABLE {schema}.{table} FORCE ROW LEVEL SECURITY;
            CREATE POLICY {PolicyName} ON {schema}.{table} USING ({condition}) WITH CHECK ({condition});
            GRANT USAGE ON SCHEMA {schema} TO {AppRole};
            GRANT {privileges} ON {schema}.{table} TO {AppRole};
            """;
    }
}
