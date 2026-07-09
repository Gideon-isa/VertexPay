using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Enums;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;

namespace VertexPay.Modules.Ledger.Application.PostWalletFunding;

public sealed class PostWalletFundingHandler
{
    private readonly ILedgerRepository _ledgerRepository;

    public PostWalletFundingHandler(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task<Result> Handle(PostWalletFundingCommand cmd, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Currency>(cmd.Currency, ignoreCase: true, out Currency currency))
        {
            return Result.Failure(LedgerErrors.InvalidCurrency(cmd.Currency));
        }

        Result<LedgerAccountReference> walletAccountResult = LedgerAccountReference.ForWallet(cmd.WalletId);
        if (walletAccountResult.IsFailure)
        {
            return Result.Failure(walletAccountResult.Error);
        }

        Result<LedgerAccountReference> clearingAccount = LedgerAccountReference.ForSystemAccount(LedgerAccountType.PaymentProviderClearingAccount);

        Result<Money> grossMoneyResult = Money.Create(cmd.Amount, currency);
        Result<LedgerTransaction> transactionResult = LedgerTransaction.Create(
            cmd.BusinessTransactionId,
            clearingAccount.Value,
            walletAccountResult.Value,
            grossMoneyResult.Value);

        if (transactionResult.IsFailure)
        {
            return Result.Failure(transactionResult.Error);
        }

        await _ledgerRepository.AddAsync(transactionResult.Value, cancellationToken);
        return Result.Success();
    }
}

