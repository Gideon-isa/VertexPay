using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Enums;

namespace VertexPay.Modules.Ledger.Domain.Service;

/// <summary>
/// Computing a balance is domain logic (PRD §4.2: "Balance = SUM of all ledger credits
/// minus debits"), but fetching the entries is not — that's ILedgerRepository's job.
/// This keeps the rule itself unit-testable without touching a database: pass in
/// whatever entries the repository fetched for one account, get back its balance.
/// </summary>
public static class LedgerBalanceCalculator
{
    public static Result<Money> Compute(IList<LedgerEntry> entries, Currency currency)
    {
        decimal credits = entries.Where(e => e.Type == LedgerEntryType.Credit).Sum(e => e.Amount.Amount);
        decimal debits = entries.Where(e => e.Type == LedgerEntryType.Debit).Sum(e => e.Amount.Amount);
        decimal net = credits - debits;

        if (net < 0)
        {
            // Should be unreachable if every entry was written via LedgerTransaction.Create —
            // see LedgerErrors.NegativeComputedBalance.
            return Result.Failure<Money>(new DomainError("400", "Ledger.NegativeComputedBalance Computed balance is negative — debit and credit sides do not balance for this account.", ErrorType.Failure));
        }

        return Money.Create(net, currency);
    }
}
