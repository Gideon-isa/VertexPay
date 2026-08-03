using VertexPay.Common.Domain;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Errors;
using VertexPay.Modules.Transactions.Domain.Repositories;

namespace VertexPay.Modules.Transactions.Application.MarkTransactionReversed;

public sealed class MarkTransactionReversedHandler(ITransactionRepository transactionRepository)
{
    public async Task<Result> Handle(MarkTransactionReversedCommand cmd, CancellationToken cancelToken)
    {
        Transaction transaction = await transactionRepository.GetByIdAsync(cmd.TransactionId, cancelToken);
        if (transaction is null)
        {
            return Result.Failure(TransactionErrors.NotFound(cmd.TransactionId));
        }

        // Per PRD §5.4 and your domain layer's own comment: this is BLOCKED once
        // Completed. If the aggregate rejects it for that reason, the caller
        // (PaymentReversedIntegrationHandler, below) needs to branch into the
        // "flag for admin review" path instead — this handler just reports the
        // rejection, it doesn't decide what happens next.
        Result result = transaction.MarkAsReversed();

        return result.IsFailure 
            ? result 
            : await SaveAndReturn(transaction, cancelToken);
    }

    private async Task<Result> SaveAndReturn(Transaction transaction, CancellationToken cancelToken)
    {
        await transactionRepository.AddAsync(transaction, cancelToken);
        return Result.Success();
    }
}
