using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Repositories;
using VertexPay.Modules.Transactions.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository : ITransactionRepository
{
    public Task AddAsync(Transaction transactionc, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Transaction?> GetByIdempotencyKeyAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
