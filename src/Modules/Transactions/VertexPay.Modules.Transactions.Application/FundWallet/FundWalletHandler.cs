using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Transactions.Application.CreateTransaction;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Domain.Enum;
using Wolverine;

namespace VertexPay.Modules.Transactions.Application.FundWallet;

public sealed class FundWalletHandler(CreateTransactionHandler createTransactionHandler, IMessageBus bus) 
{
    public async Task<Result<InitiatePaymentResult>> Handle(FundWalletCommand cmd, CancellationToken cancelToken)
    {
        Result<Transaction> transactionResult = await createTransactionHandler.HandleAsync(
            new CreateTransactionCommand(cmd.VertexExecutionContext, TransactionType.WalletFunding, cmd.Amount, cmd.Currency, cmd.IdempotencyKeyValue), cancelToken);

        if (transactionResult.IsFailure)
        {
            return Result.Failure<InitiatePaymentResult>(transactionResult.Error);
        }

        // STEP 2 — THIS is where the synchronous cross-module call happens.
        // FundWalletHandler KNOWS this is specifically a wallet-funding flow —
        // it doesn't need an "if type == WalletFunding" check, because this
        // handler only ever exists to handle wallet funding. The type-checking
        // concern you were worried about doesn't need to live in CreateTransactionHandler
        // OR here — it's structurally guaranteed by which handler you're in.
        Result<InitiatePaymentResult> paymentResult = await bus.InvokeAsync<Result<InitiatePaymentResult>>(new InitiatePaymentCommand(transactionResult.Value.Id, cmd.Amount, cmd.Currency.ToString(), cmd.CustomerReference, cmd.Provider));

        return paymentResult;
    }
}

