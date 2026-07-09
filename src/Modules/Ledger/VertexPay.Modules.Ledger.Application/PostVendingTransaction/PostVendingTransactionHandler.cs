using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Enums;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;
using VertexPay.Modules.Ledger.Domain.Service;

namespace VertexPay.Modules.Ledger.Application.PostVendingTransaction;

public sealed class PostVendingTransactionHandler
{
    private readonly ICommissionPolicyRepository _policyRepository;
    private readonly ILedgerRepository _ledgerRepository;

    public PostVendingTransactionHandler(
        ICommissionPolicyRepository policyRepository,
        ILedgerRepository ledgerRepository)
    {
        _policyRepository = policyRepository;
        _ledgerRepository = ledgerRepository;
    }

    public async Task<Result> Handle(PostVendingTransactionCommand cmd, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Currency>(cmd.Currency, ignoreCase: true, out Currency currency))
        {
            return Result.Failure(LedgerErrors.InvalidCurrency(cmd.Currency));
        }

        if (!Enum.TryParse<UtilityType>(cmd.UtilityType, ignoreCase: true, out UtilityType utilityType))
        {
            return Result.Failure(LedgerErrors.InvalidCurrency(cmd.Currency));
        }

        CommissionPolicy policy = await _policyRepository.GetActiveAsync(cmd.ProviderId, utilityType, cancellationToken);

        if (policy is null)
        {
            return Result.Failure(CommissionPolicyError.NoActiveCommissionPolicy(cmd.ProviderId, cmd.UtilityType));
        }

        Result<LedgerAccountReference> walletAccountResult = LedgerAccountReference.ForWallet(cmd.WalletId);
        if (walletAccountResult.IsFailure)
        {
            return Result.Failure(walletAccountResult.Error);
        }

        var providerPayableAccount = LedgerAccountReference.ForSystemAccount(LedgerAccountType.UtilityProviderPayableAccount);

        var platformRevenueAccount = LedgerAccountReference.ForSystemAccount(LedgerAccountType.PlatformRevenueAccount);

        Result<Money> grossMoneyResult = Money.Create(cmd.GrossAmount, currency);

        if (grossMoneyResult.IsFailure)
        {
            return Result.Failure(grossMoneyResult.Error);
        }

        Result<VendingPostingPlan> planResult = VendingPostingPlanner.Plan(
            policy, 
            cmd.BusinessTransactionId, 
            walletAccountResult.Value, 
            providerPayableAccount, 
            platformRevenueAccount, 
            grossMoneyResult.Value);

        if (planResult.IsFailure) 
        {
            return Result.Failure(planResult.Error);
        }

        VendingPostingPlan plan = planResult.Value;

        LedgerTransaction[] transactions = plan.CommissionTransaction is null
            ? [ plan.FundingTransaction ]
            : [ plan.FundingTransaction, plan.CommissionTransaction ];

        await _ledgerRepository.AddRangeAsync(transactions, cancellationToken);

        return Result.Success();
    }
}
