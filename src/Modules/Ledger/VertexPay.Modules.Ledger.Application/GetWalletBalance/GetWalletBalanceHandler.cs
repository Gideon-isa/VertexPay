using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;
using VertexPay.Modules.Ledger.Domain.Service;

namespace VertexPay.Modules.Ledger.Application.GetWalletBalance;

public sealed class GetWalletBalanceHandler
{
    private readonly ILedgerRepository _ledgerRepository;

    public GetWalletBalanceHandler(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task<Result<Money>> Handle(GetWalletBalanceQuery cmd, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Currency>(cmd.Currency, ignoreCase: true, out Currency currency))
        {
            return Result.Failure<Money>(LedgerErrors.InvalidCurrency(cmd.Currency));
        }

        Result<LedgerAccountReference> accountResult = LedgerAccountReference.ForWallet(cmd.WalletId);

        if (accountResult.IsFailure)
        {
            return Result.Failure<Money>(accountResult.Error);
        }

        IReadOnlyList<LedgerEntry> entries = await _ledgerRepository.GetEntriesForAccountAsync(accountResult.Value, cancellationToken);

        return LedgerBalanceCalculator.Compute([.. entries], currency);
    }
}
