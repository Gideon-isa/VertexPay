using VertexPay.Common.Application.ExecutionContext;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Abstractions;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Modules.Transactions.Application.Abstractions.Data;
using VertexPay.Modules.Transactions.Application.CreateTransaction;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Enum;
using VertexPay.Modules.Transactions.Domain.Errors;
using Wolverine;

namespace VertexPay.Modules.Transactions.Application.PurchaseUtility;

public sealed class PurchaseUtilityHandler(
    CreateTransactionHandler createTransactionHandler, 
    IUnitOfWork unitOfWork,
    IWalletIdReader walletReader,
    IMessageBus bus
    )
{
    public async Task<Result> HandleAsync(PurchaseUtilityCommand cmd, CancellationToken cancelToken)
    {
        var transactionCommand = new CreateTransactionCommand(cmd.VertexExecutionContext, TransactionType.AirtimePurchase, cmd.Amount, cmd.Currency, cmd.IdempotencyKey);

        Result<Transaction> transactionResult = await createTransactionHandler.HandleAsync(transactionCommand, cancelToken);
        
        if (transactionResult.IsFailure)
        {
            return Result.Failure(transactionResult.Error);
        }

        Guid userId = UserExecutionContext.GetLoginUserId(cmd.VertexExecutionContext);
        Result<Guid> walletIdResult = await walletReader.GetWalletIdByUserIdAsync(userId, cancelToken);
        if (walletIdResult.IsFailure)
        {
            return Result.Failure(TransactionErrors.WalletNotFoundForUser(userId));
        }
        Result ledgerResult = await bus.InvokeAsync<Result>(new PostVendingTransactionCommand(
            transactionResult.Value.Id,
            walletIdResult.Value,
            cmd.ProviderId,
            cmd.UtilityType.ToString(),
            cmd.Amount, 
            cmd.Currency.ToString()));

        if (ledgerResult.IsFailure)
        {
            return ledgerResult;    
        }

        Result markPaidResult = transactionResult.Value.MarkAsPaidRequiringFulfillment(
            cmd.ProviderId, cmd.RecipientReference, cmd.AdditionalDetail, walletIdResult.Value);

        if (markPaidResult.IsFailure)
        {
            return ledgerResult;
        }
        await unitOfWork.SaveChangesAsync(cancelToken);

        return Result.Success();
    }
}

   

