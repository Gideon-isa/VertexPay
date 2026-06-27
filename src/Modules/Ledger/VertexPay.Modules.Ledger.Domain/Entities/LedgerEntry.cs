using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Enums;

namespace VertexPay.Modules.Ledger.Domain.Entities;

/// <summary>
/// One immutable posting line. Per PRD §4.3: "no delete or update operations — only
/// inserts." There are deliberately no mutation methods anywhere on this type, and the
/// constructor is internal — the only way a LedgerEntry comes into existence is as one
/// of the two balanced sides created inside LedgerTransaction.Create.
/// </summary>
public sealed class LedgerEntry : Entity<Guid>
{
    private LedgerEntry()
    {
        // EF Core
    }

    internal LedgerEntry(
        Guid id,
        LedgerAccountReference account,
        LedgerEntryType type,
        Money amount,
        Guid ledgerTransactionId,
        DateTime createdAtUtc)
        : base(id)
    {
        Account = account;
        Type = type;
        Amount = amount;
        LedgerTransactionId = ledgerTransactionId;
        CreatedAtUtc = createdAtUtc;
    }

    public LedgerAccountReference Account { get; private set; } = null!;

    public LedgerEntryType Type { get; private set; }

    public Money Amount { get; private set; } = null!;

    /// <summary>
    /// Correlates the two lines of one posting back to their parent LedgerTransaction.
    /// </summary>
    public Guid LedgerTransactionId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

}
