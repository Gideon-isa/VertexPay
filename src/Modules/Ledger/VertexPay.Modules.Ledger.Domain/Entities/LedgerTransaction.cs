using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.DomainEvents;
using VertexPay.Modules.Ledger.Domain.Enums;

namespace VertexPay.Modules.Ledger.Domain.Entities;

public sealed class LedgerTransaction : AggregateRoot<Guid>
{
    private readonly List<LedgerEntry> _entries = new();

    private LedgerTransaction()
    {
        // EF Core
    }

    private LedgerTransaction(Guid id, Guid businessTransactionId, DateTimeOffset createdAtUtc, Guid? reversesLedgerTransactionId)
        : base(id)
    {
        BusinessTransactionId = businessTransactionId;
        CreatedAtUtc = createdAtUtc;
        ReversesLedgerTransactionId = reversesLedgerTransactionId;
    }

    public Guid BusinessTransactionId { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    /// <summary>
    /// Set when this posting exists to reverse an earlier one (PRD §4.3 refund example
    /// — "mirrors the original purchase entry"). Null for ordinary postings.
    /// </summary>
    public Guid? ReversesLedgerTransactionId { get; private set; }

    public IReadOnlyCollection<LedgerEntry> Entries => _entries.AsReadOnly();

    public LedgerEntry DebitEntry => _entries.Single(e => e.Type == LedgerEntryType.Debit);

    public LedgerEntry CreditEntry => _entries.Single(e => e.Type == LedgerEntryType.Credit);

    /// <summary>
    /// Creates a balanced posting: amount moves out of debitAccount and into
    /// creditAccount. Both lines always carry the same amount and currency — there is no
    /// code path that can construct an unbalanced LedgerTransaction.
    /// </summary>
    public static Result<LedgerTransaction> Create(
        Guid businessTransactionId,
        LedgerAccountReference debitAccount,
        LedgerAccountReference creditAccount,
        Money amount,
        Guid? reversesLedgerTransactionId = null)
    {
        if (businessTransactionId == Guid.Empty)
        {
            return Result.Failure<LedgerTransaction>(
                new DomainError("400", "Ledger.InvalidBusinessTransactionId, A ledger transaction must be linked to a valid business transaction.", ErrorType.Failure));
        }

        if (amount.IsZero)
        {
            return Result.Failure<LedgerTransaction>(new DomainError("400", "Ledger.AmountMustBePositive, A ledger posting amount must be greater than zero.", ErrorType.Failure));
        }

        if (debitAccount == creditAccount)
        {
            return Result.Failure<LedgerTransaction>(new DomainError("400", "Ledger.AccountsMustDiffer The debit and credit accounts in a posting must be different.", ErrorType.Failure));
        }

        var ledgerTransaction = new LedgerTransaction(Guid.NewGuid(), businessTransactionId, DateTimeOffset.Now, reversesLedgerTransactionId);
        DateTimeOffset postedAt = ledgerTransaction.CreatedAtUtc;

        ledgerTransaction._entries.Add(new LedgerEntry(Guid.NewGuid(), debitAccount, LedgerEntryType.Debit,  amount, ledgerTransaction.Id, postedAt));
        ledgerTransaction._entries.Add(new LedgerEntry(Guid.NewGuid(), creditAccount, LedgerEntryType.Credit, amount, ledgerTransaction.Id, postedAt));

        ledgerTransaction.Raise(new LedgerTransactionPostedDomainEvent(
            ledgerTransaction.Id, businessTransactionId, debitAccount, creditAccount, amount));

        return ledgerTransaction;
    }

    /// <summary>
    /// Produces a brand-new LedgerTransaction that mirrors and cancels an earlier one —
    /// debit and credit sides swapped, same amount. Because postings are append-only,
    /// "reversing" can never mean editing or deleting the original row; it always means
    /// writing a new one (PRD §4.3 refund example, §5.3 failure/refund flow).
    /// </summary>
    public static Result<LedgerTransaction> Reverse(LedgerTransaction original, Guid reversalBusinessTransactionId)
    {
        if (original is null)
        {
            return Result.Failure<LedgerTransaction>(new DomainError("400", "Ledger.OriginalTransactionRequired, A ledger transaction reversal requires the original transaction.", ErrorType.Failure));
        }

        return Create(
            reversalBusinessTransactionId,
            debitAccount: original.CreditEntry.Account,
            creditAccount: original.DebitEntry.Account,
            amount: original.DebitEntry.Amount,
            reversesLedgerTransactionId: original.Id);
    }
}
