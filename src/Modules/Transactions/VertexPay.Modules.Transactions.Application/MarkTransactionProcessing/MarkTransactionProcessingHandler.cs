using VertexPay.Common.Domain;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Errors;
using VertexPay.Modules.Transactions.Domain.Repositories;

namespace VertexPay.Modules.Transactions.Application.MarkTransactionProcessing;

public sealed class MarkTransactionProcessingHandler(ITransactionRepository transactionRepository)
{
    public async Task<Result> Handle(MarkTransactionProcessingCommand cmd, CancellationToken cancelToken)
    {
        Transaction transaction = await transactionRepository.GetByIdAsync(cmd.TransactionId, cancelToken);
        if (transaction is null)
        {
            return Result.Failure(TransactionErrors.NotFound(cmd.TransactionId));
        }
        Result result = transaction.MarkAsProcessing();
        if (result.IsFailure)
        {
            return result;
        }
        await transactionRepository.AddAsync(transaction, cancelToken);
        return Result.Success();
    }
}

