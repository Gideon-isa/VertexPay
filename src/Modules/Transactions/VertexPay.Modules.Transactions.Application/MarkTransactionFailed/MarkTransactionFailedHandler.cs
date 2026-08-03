using VertexPay.Common.Domain;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Errors;
using VertexPay.Modules.Transactions.Domain.Repositories;

namespace VertexPay.Modules.Transactions.Application.MarkTransactionFailed;

public sealed class MarkTransactionFailedHandler(ITransactionRepository transactionRepository)
{
    public async Task<Result> Handle(MarkTransactionFailedCommand cmd, CancellationToken cancelToken)
    {
        Transaction transaction = await transactionRepository.GetByIdAsync(cmd.TransactionId, cancelToken);
        if (transaction is null)
        {
            return Result.Failure(TransactionErrors.NotFound(cmd.TransactionId));
        }
        Result result = transaction.MarkAsFailed(cmd.Reason);
        if (result.IsFailure)
        {
            return result;
        }
        await transactionRepository.AddAsync(transaction, cancelToken);
        return Result.Success();
    }
}
