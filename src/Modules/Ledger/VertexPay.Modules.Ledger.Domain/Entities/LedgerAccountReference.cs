using VertexPay.Common.Domain;
using VertexPay.Modules.Ledger.Domain.Enums;

namespace VertexPay.Modules.Ledger.Domain.Entities;

/// <summary>
/// Identifies one side of a double-entry posting. A UserWallet reference carries the
/// WalletId it points at; system accounts (clearing, payable, revenue) don't reference
/// any particular row — there's exactly one of each per currency, at least at MVP scale.
/// </summary>
public sealed class LedgerAccountReference : Entity<Guid>
{
    private LedgerAccountReference(LedgerAccountType type, Guid? referenceId)
    {
        Type = type;
        ReferenceId = referenceId;
    }

    public LedgerAccountType Type { get; }

    public Guid? ReferenceId { get; }

    public static Result<LedgerAccountReference> ForWallet(Guid walletId)
    {
        if (walletId == Guid.Empty)
        {
            return Result.Failure<LedgerAccountReference>(new DomainError("404", "A wallet account reference requires a valid wallet id.", ErrorType.Failure));
        }

        return new LedgerAccountReference(LedgerAccountType.UserWallet, walletId);
    }

    public static LedgerAccountReference ForSystemAccount(LedgerAccountType type)
    {
        if (type == LedgerAccountType.UserWallet)
        {
            // Programmer error, not a domain validation failure — callers must use
            // ForWallet(...) for user wallet accounts since those require a reference id.
            throw new InvalidOperationException("Use ForWallet(walletId) for UserWallet accounts.");
        }

        return new LedgerAccountReference(type, referenceId: null);
    }

}
