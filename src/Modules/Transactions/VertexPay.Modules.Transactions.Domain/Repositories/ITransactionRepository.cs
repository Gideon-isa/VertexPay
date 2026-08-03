using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Call this BEFORE Transaction.Create — if it returns a transaction, that's the
    /// idempotency check succeeding: return the existing transaction instead of
    /// creating a duplicate. This is where "enforce idempotency at the transaction
    /// level" (PRD §4.5) actually lives; the aggregate itself has no way to enforce it.
    /// </summary>
    Task<Transaction?> GetByIdempotencyKeyAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default);

    Task AddAsync(Transaction transactionc, CancellationToken cancellationToken);
}
