using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Domain;

public interface ILedgerRepository
{
    Task AddAsync(LedgerTransaction transaction, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<LedgerTransaction> transactions, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LedgerTransaction>> GetByBusinessTransactionIdAsync(Guid businessTransactionId, CancellationToken ct = default);

    Task<LedgerTransaction?> GetByIdAsync(Guid ledgerTransactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Every entry ever posted to this account, in both directions. Feed the result
    /// straight into LedgerBalanceCalculator.Compute to get the current balance —
    /// this is what backs Wallet's "balance retrieval (computed, not cached)" rule.
    /// </summary>
    Task<IReadOnlyList<LedgerEntry>> GetEntriesForAccountAsync(LedgerAccountReference account, CancellationToken cancellationToken = default);

    /// <summary>
    /// Append-only by design — there is intentionally no Update or Delete here.
    /// </summary>
    void Insert(LedgerTransaction ledgerTransaction);

}
