using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Repositories;

namespace VertexPay.Modules.Ledger.Infrastructure.Persistence.Repositories;

internal sealed class LedgerRepository : ILedgerRepository
{
    public Task AddAsync(LedgerTransaction transaction, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task AddRangeAsync(IEnumerable<LedgerTransaction> transactions, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<LedgerTransaction>> GetByBusinessTransactionIdAsync(Guid businessTransactionId, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<LedgerTransaction?> GetByIdAsync(Guid ledgerTransactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<LedgerEntry>> GetEntriesForAccountAsync(LedgerAccountReference account, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
