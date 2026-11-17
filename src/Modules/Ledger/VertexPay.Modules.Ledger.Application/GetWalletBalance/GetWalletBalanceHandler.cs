using System.ComponentModel;
using VertexPay.Common.Application.Extensions;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Modules.Ledger.Application.Abstractions.Queries;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;
using VertexPay.Modules.Ledger.Domain.Service;

namespace VertexPay.Modules.Ledger.Application.GetWalletBalance;

public sealed class GetWalletBalanceHandler
{
    private readonly ILedgerQuery _ledgerQuery;

    public GetWalletBalanceHandler(ILedgerQuery ledgerRepository)
    {
        _ledgerQuery = ledgerRepository;
    }

    public async Task<Result<GetWalletBalanceResponse>> Handle(GetWalletBalanceQuery cmd, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Currency>(cmd.Currency, ignoreCase: true, out Currency currency))
        {
            return Result.Failure<GetWalletBalanceResponse>(LedgerErrors.InvalidCurrency(cmd.Currency));
        }

        Result<LedgerAccountReference> accountResult = LedgerAccountReference.ForWallet(cmd.WalletId);

        if (accountResult.IsFailure)
        {
            return Result.Failure<GetWalletBalanceResponse>(accountResult.Error);
        }

        IReadOnlyList<LedgerEntry> entries = await _ledgerQuery.GetEntriesForAccountAsync(accountResult.Value, cancellationToken);

        Result<Money> balanceResult = LedgerBalanceCalculator.Compute([.. entries], currency);

        if (balanceResult.IsFailure)
        {
            return Result.Failure<GetWalletBalanceResponse>(balanceResult.Error);
        }

        return new GetWalletBalanceResponse(balanceResult.Value.Amount, balanceResult.Value.Currency.ToString());

    }

}
