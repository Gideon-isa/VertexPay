using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Errors;
using VertexPay.Modules.Transactions.Domain.Repositories;

namespace VertexPay.Modules.Transactions.Application.MarkTransactionRefunded;

public sealed class MarkTransactionRefundedHandler(ITransactionRepository transactionRepository)
{
    public async Task<Result> Handle(MarkTransactionRefundedCommand cmd, CancellationToken cancelToken)
    {
        Transaction? transaction = await transactionRepository.GetByIdAsync(cmd.TransactionId, cancelToken);
        if (transaction is null)
        {
            return Result.Failure(TransactionErrors.NotFound(cmd.TransactionId));
        }

        if (!Enum.TryParse<Currency>(cmd.Currency, true, out Currency currency))
        {
            return Result.Failure(TransactionErrors.InvalidCurrency(cmd.Currency));
        }

        Result<Money> refundAmountResult = Money.Create(cmd.RefundAmount, currency);
        if (refundAmountResult.IsFailure)
        {
            return Result.Failure(refundAmountResult.Error);
        }

        // Idempotent-by-design at the aggregate level (returns Success on an
        // already-Refunded transaction per your own domain code) — this handler
        // doesn't need its own duplicate-check, the aggregate already absorbed it.
        Result result = transaction.MarkAsRefunded(refundAmountResult.Value);
        if (result.IsFailure)
        {
            return result;
        }

        await transactionRepository.AddAsync(transaction, cancelToken);
        return Result.Success();
    }
}




