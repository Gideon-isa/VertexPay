using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Infrastructure.Database;

namespace VertexPay.Modules.Ledger.Infrastructure.Persistence.Queries;

internal static class LedgerSql
{
    public const string GetEntriesForAccountSql = 
        $"""
        SELECT *
        FROM {Schemas.Ledger}.ledger_entries
        WHERE account_reference_id = @ReferenceId 
        AND account_type = @AccountType
        """;
}
