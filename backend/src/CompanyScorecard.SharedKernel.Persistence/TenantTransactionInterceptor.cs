using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CompanyScorecard.SharedKernel.Persistence;

/// <summary>
/// Tells the database which tenant a transaction runs for. The setting ends with the transaction, so a
/// pooled connection never carries it to the next request. Without a tenant nothing is set.
/// </summary>
internal sealed class TenantTransactionInterceptor : DbTransactionInterceptor
{
    public static readonly TenantTransactionInterceptor Instance = new();

    public override DbTransaction TransactionStarted(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result)
    {
        using var command = CreateCommand(result, eventData.Context);
        command?.ExecuteNonQuery();
        return result;
    }

    public override async ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result,
        CancellationToken cancellationToken = default)
    {
        var command = CreateCommand(result, eventData.Context);
        if (command is not null)
        {
            await using (command.ConfigureAwait(false))
            {
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return result;
    }

    private static DbCommand? CreateCommand(DbTransaction transaction, DbContext? context)
    {
        if (context is not TenantDbContext { OrganizationId: { } organizationId })
        {
            return null;
        }

        var command = transaction.Connection!.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = $"SELECT set_config('{TenantIsolation.Setting}', @organization_id, true)";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "organization_id";
        parameter.Value = organizationId.ToString();
        command.Parameters.Add(parameter);
        return command;
    }
}
