using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Data;
using VertexPay.Modules.Ledger.Application.Abstractions.Queries;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Infrastructure.Persistence.Queries;

internal sealed class LedgerQuery(IDbConnectionFactory dbConnectionFactory) : ILedgerQuery
{
    public async Task<IReadOnlyList<LedgerEntry>> GetEntriesForAccountAsync(LedgerAccountReference account, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        string sql = LedgerSql.GetEntriesForAccountSql;
        return (await connection.QueryAsync<LedgerEntry>(
            sql, 
            new 
            {
                account.ReferenceId, 
                AccountType = account.Type.ToString()
            }))
            .ToList();
    }
}
