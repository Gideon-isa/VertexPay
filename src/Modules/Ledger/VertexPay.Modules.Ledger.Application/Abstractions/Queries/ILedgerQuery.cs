using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Application.Abstractions.Queries;

public interface ILedgerQuery
{
    /// <summary>
    /// Every entry ever posted to this account, in both directions. Feed the result
    /// straight into LedgerBalanceCalculator.Compute to get the current balance —
    /// this is what backs Wallet's "balance retrieval (computed, not cached)" rule.
    /// </summary>
    Task<IReadOnlyList<LedgerEntry>> GetEntriesForAccountAsync(LedgerAccountReference account, CancellationToken cancellationToken = default);
}
