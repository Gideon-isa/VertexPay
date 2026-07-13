using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Domain.Service;

/// <summary>
/// Pure domain logic: given an already-loaded CommissionPolicy, produces the TWO
/// balanced LedgerTransactions a vending purchase requires. Knows nothing about
/// repositories, the event bus, or persistence — every input is an in-memory domain
/// object or value, every output is an in-memory domain object. Fully unit-testable
/// with hand-built objects and zero mocks.
/// </summary>
public sealed class VendingPostingPlanner
{
    public static Result<VendingPostingPlan> Plan(
        CommissionPolicy policy, 
        Guid businessTransactionId, 
        LedgerAccountReference userWalletAccount, 
        LedgerAccountReference providerPayableAccount, 
        LedgerAccountReference platformRevenueAccount, 
        Money grossAmount)
    {
        CommissionCalculation calc = policy.Calculate(grossAmount.Amount);

        // Transaction 1: user pays the full gross amount to the provider's payable account.
        // This is the "user → provider" leg — always happens, commission or not.
        Result<LedgerTransaction> fundingResult = LedgerTransaction.Create(
            businessTransactionId,
            debitAccount: userWalletAccount,
            creditAccount: providerPayableAccount,
            amount: grossAmount);

        if (fundingResult.IsFailure)
        {
            return Result<LedgerTransaction>.Failure<VendingPostingPlan>(fundingResult.Error);
        }

        // No commission configured as a non-zero amount? Skip transaction 2 entirely —
        // there's nothing to carve out, and LedgerTransaction.Create rejects zero amounts.
        if (calc.CommissionAmount == 0)
        {
            return new VendingPostingPlan(fundingResult.Value, CommissionTransaction: null);
        }

        // Transaction 2: redirect the commission slice out of what's payable to the
        // provider, into VertexPay's own revenue account. Same BusinessTransactionId —
        // both legs of this purchase correlate back to one business event.
        Result<Money> commissionMoney = Money.Create(calc.CommissionAmount, grossAmount.Currency);

        Result<LedgerTransaction> commissionResult = LedgerTransaction.Create(
            businessTransactionId: businessTransactionId,
            debitAccount: providerPayableAccount,
            creditAccount: platformRevenueAccount,
            amount: commissionMoney.Value);

        if (commissionResult.IsFailure)
        {
            return Result.Failure<VendingPostingPlan>(new DomainError("400", "error processing platform commssion", ErrorType.Failure));
        }

        return new VendingPostingPlan(fundingResult.Value, commissionResult.Value);
    }
}
