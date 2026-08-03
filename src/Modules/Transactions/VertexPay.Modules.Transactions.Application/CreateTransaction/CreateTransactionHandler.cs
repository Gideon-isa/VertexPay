using VertexPay.Common.Application.ExecutionContext;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Repositories;
using VertexPay.Modules.Transactions.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Application.CreateTransaction;

public sealed class CreateTransactionHandler(ITransactionRepository transactionRepository)
{
    public async Task<Result<Transaction>> HandleAsync(CreateTransactionCommand cmd, CancellationToken cancelToken)
    {
        Result<IdempotencyKey> idempotencyKey = IdempotencyKey.Create(cmd.IdempotencyKeyValue);

        if (idempotencyKey.IsFailure)
        {
            return Result.Failure<Transaction>(idempotencyKey.Error);
        }

        Transaction existing = await transactionRepository.GetByIdempotencyKeyAsync(idempotencyKey.Value, cancelToken);

        if (existing is not null)
        {
            return Result.Success(existing);
        }

        Result<Money> amountResult = Money.Create(cmd.Amount, cmd.Currency);
        if (amountResult.IsFailure)
        {
            return Result.Failure<Transaction>(amountResult.Error);
        }
        Guid userId = UserExecutionContext.GetLoginUserId(cmd.ExecutionContext);
        Result<Transaction> transactionResult = Transaction.Create(userId, cmd.Type, amountResult.Value, idempotencyKey.Value);

        if (transactionResult.IsFailure)
        {
            return Result.Failure<Transaction>(transactionResult.Error);
        }

        await transactionRepository.AddAsync(transactionResult.Value, cancelToken);

        return Result.Success<Transaction>(transactionResult.Value);
    }
}
