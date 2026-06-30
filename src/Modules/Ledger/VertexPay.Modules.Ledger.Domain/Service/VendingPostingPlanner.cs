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

        Result<LedgerTransaction> fundingResult = LedgerTransaction.Create(
            businessTransactionId,
            debitAccount: userWalletAccount,
            creditAccount: providerPayableAccount,
            amount: grossAmount);

        if (fundingResult.IsFailure)
        {
            return Result<LedgerTransaction>.Failure<VendingPostingPlan>(fundingResult.Error);
        }

        if (calc.CommissionAmount == 0)
        {
            return new VendingPostingPlan(fundingResult.Value, ComissionTransaction: null);
        }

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


/// <summary>
/// The output of planning — one or two LedgerTransactions ready to be persisted
/// together. Not an entity, not persisted on its own; just a carrier between the
/// domain service and the application handler.
/// </summary>
public sealed record VendingPostingPlan(
    LedgerTransaction FundingTransaction, 
    LedgerTransaction? ComissionTransaction);
