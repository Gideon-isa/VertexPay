using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Wallets.Domain.Enum;
using VertexPay.Modules.Wallets.Domain.Events;

namespace VertexPay.Modules.Wallets.Domain.Entities;

/// <summary>
/// The user-facing financial container (PRD §4.2).
///
/// Deliberately has NO balance field. Balance is always a derived value — the sum of
/// CREDIT minus DEBIT ledger entries for this wallet, owned by the Ledger module. Any
/// operation here that needs to reason about balance (e.g. Close) takes the balance in
/// as a parameter rather than computing or caching it itself. That keeps "ledger is the
/// source of truth" true by construction, not by convention.
/// </summary>
public sealed class Wallet : AggregateRoot<Guid>
{
    private Wallet()
    {
        // EF Core
    }

    private Wallet(Guid id, Guid userId, WalletStatus status)
        : base(id)
    {
        UserId = userId;
        Status = status;
    }

    public Guid UserId { get; private set; }

    public WalletStatus Status { get; private set; }

    public ClosureReasonType? ClosureType  { get; private set; }

    public FreezeReasonType? FreezeType { get; private set; }

    public DateTimeOffset? FrozenAtUtc { get; private set; }

    public DateTimeOffset? ClosedAtUtc { get; private set; }

    public string? FreezeReason { get; private set; }
    public string? ClosureReason { get; private set; }

    /// <summary>
    /// Creates a new, Active wallet for a user. Call this right after registration —
    /// the application layer typically does this in reaction to a UserRegistered event
    /// rather than inline in the registration handler, so the Wallet module stays
    /// decoupled from the Users module.
    /// </summary>
    public static Result<Wallet> Create(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<Wallet>(new DomainError("404", "UserId can not be empty", ErrorType.NotFound));
        }

        var wallet = new Wallet(Guid.NewGuid(), userId, WalletStatus.Active);

        wallet.Raise(new WalletCreatedDomainEvent(wallet.Id, wallet.UserId));

        return wallet;
    }

    /// <summary>
    /// Risk-triggered freeze. No debits are allowed while frozen; credits may still be
    /// permitted (PRD §4.2 marks that as configurable — enforce that policy in
    /// EnsureCanCredit/EnsureCanDebit below, not by the caller re-checking Status).
    /// </summary>
    public Result Freeze(string reason, FreezeReasonType freezeType)
    {
        if (Status == WalletStatus.Closed)
        {
            return Result.Failure(new DomainError("404", "Cannot Freeze Closed Wallet", ErrorType.Problem));
        }

        if (Status == WalletStatus.Frozen)
        {
            return Result.Failure(new DomainError("404", "Wallet is already frozen", ErrorType.Conflict));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("404", "Reason is required to freeze wallet", ErrorType.Conflict));
        }

        Status = WalletStatus.Frozen;
        FrozenAtUtc = DateTimeOffset.Now;
        FreezeReason = reason;
        FreezeType = freezeType;

        Raise(new WalletFrozenDomainEvent(Id, reason));

        return Result.Success();
    }

    public Result Unfreeze()
    {
        if (Status != WalletStatus.Frozen)
        {
            return Result.Failure(new DomainError("404", "Wallet is not frozen", ErrorType.Conflict));
        }

        Status = WalletStatus.Active;
        FrozenAtUtc = null;
        FreezeReason = null;

        Raise(new WalletUnfrozenDomainEvent(Id));

        return Result.Success();
    }

    /// <summary>
    /// Permanently closes the wallet. The caller (application layer) is responsible for
    /// querying the Ledger module for the current balance and passing it in — the
    /// aggregate enforces the rule, but does not and cannot compute the balance itself.
    /// </summary>
    public Result Close(Money currentBalance, ClosureReasonType closureReasonType, string? closeReason)
    {
        if (Status == WalletStatus.Closed)
        {
            return Result.Failure(new DomainError("404", "Wallet is already closed", ErrorType.Conflict));
        }

        if (!currentBalance.IsZero)
        {
            return Result.Failure(new DomainError("404", "Balance must be zero to close wallet", ErrorType.Conflict));
        }

        Status = WalletStatus.Closed;
        ClosureType = closureReasonType;
        ClosureReason = closeReason;
        ClosedAtUtc = DateTimeOffset.Now;

        Raise(new WalletClosedDomainEvent(Id));

        return Result.Success();
    }

    /// <summary>
    /// Guard the Transaction/Ledger modules should call before writing a debit entry
    /// against this wallet. Centralizing the rule here means "what counts as debitable"
    /// only ever needs to change in one place.
    /// </summary>
    public Result EnsureCanDebit()
    {
        return Status switch
        {
            WalletStatus.Active => Result.Success(),
            WalletStatus.Frozen => Result.Failure(new DomainError("404", "Wallet is frozen", ErrorType.Problem)),
            WalletStatus.Closed => Result.Failure(new DomainError("404", "Wallet is closed", ErrorType.Problem)),
            _ => Result.Failure(new DomainError("404", "Invalid wallet status", ErrorType.Problem))
        };
    }

    /// <summary>
    /// Guard for credit entries (funding, refunds). Frozen wallets may still receive
    /// credits per PRD §4.2 ("credits may be permitted (configurable)") — flip this to
    /// also reject Frozen if your risk policy decides otherwise.
    /// </summary>
    public Result EnsureCanCredit()
    {
        return Status == WalletStatus.Closed
            ? Result.Failure(new DomainError("404", "Wallet is closed", ErrorType.Problem))
            : Result.Success();
    }

}

public enum FreezeReasonType
{
    KycRejected,
    Dormant,
    FraudSuspected,
}

public enum ClosureReasonType
{
    UserRequested,
    KycRejected,
    Dormant,
    FraudSuspected,
}
