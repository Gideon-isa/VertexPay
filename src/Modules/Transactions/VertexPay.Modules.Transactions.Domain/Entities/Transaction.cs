using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.DomainEvents;
using VertexPay.Modules.Transactions.Domain.Enum;
using VertexPay.Modules.Transactions.Domain.Errors;
using VertexPay.Modules.Transactions.Domain.ValueObjects;
using TransactionStatus = VertexPay.Modules.Transactions.Domain.Enum.TransactionStatus;

namespace VertexPay.Modules.Transactions.Domain.Entities;

/// <summary>
/// The central orchestrator (PRD §4.5). Every financial operation — funding or a utility
/// purchase — is represented as one Transaction with a full lifecycle. Each lifecycle
/// step is its own intention-revealing method rather than a generic SetStatus, so an
/// invalid transition is a compile-time-discoverable call, not a runtime surprise.
///
/// Idempotency (PRD §2.3 / §4.5 "enforce idempotency at the transaction level") is NOT
/// implemented inside this aggregate — it's enforced by the application layer checking
/// ITransactionRepository.GetByIdempotencyKeyAsync before ever calling Create. The
/// aggregate has no way to know "have I been asked to do this before"; only the
/// repository lookup can answer that.
/// </summary>
public sealed class Transaction : AggregateRoot<Guid>
{
    private Transaction()
    {
        // EF Core
    }

    private Transaction(Guid id, Guid userId, TransactionType type, Money amount, IdempotencyKey idempotencyKey, DateTimeOffset createdAtUtc)
        : base(id)
    {
        UserId = userId;
        Type = type;
        Amount = amount;
        IdempotencyKey = idempotencyKey;
        Status = TransactionStatus.Pending;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid UserId { get; private set; }

    public TransactionType Type { get; private set; }

    public Money Amount { get; private set; } = null!;

    public IdempotencyKey IdempotencyKey { get; private set; } = null!;

    public TransactionStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public string? FailureReason { get; private set; }

    /// <summary>
    /// WalletFunding and WalletRefund settle directly against the ledger and skip
    /// Processing entirely; the three purchase types always go through it.
    /// </summary>
    public bool RequiresFulfillment =>
        Type is TransactionType.AirtimePurchase or TransactionType.ElectricityPurchase or TransactionType.CableTVSubscription;

    public static Result<Transaction> Create(Guid userId, TransactionType type, Money amount, IdempotencyKey idempotencyKey)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<Transaction>(new DomainError("400", "Transaction.InvalidUserId, A transaction must be linked to a valid user.", ErrorType.Failure));
        }

        if (amount.IsZero)
        {
            return Result.Failure<Transaction>(new DomainError("400", "Transaction.AmountMustBePositive Transaction amount must be greater than zero.", ErrorType.Failure));
        }

        var transaction = new Transaction(Guid.NewGuid(), userId, type, amount, idempotencyKey, DateTime.UtcNow);

        transaction.Raise(new TransactionCreatedDomainEvent(transaction.Id, type, userId, amount, transaction.CreatedAt));

        return transaction;
    }

    /// <summary>
    /// Payment confirmed (funding) or wallet debited (purchase) — see PRD §5.1 and §5.2,
    /// both of which transition to Paid for different underlying reasons.
    /// </summary>
    public Result MarkAsPaid()
    {
        if (Status != TransactionStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Paid}.", ErrorType.Conflict));
        }

        return Transition(TransactionStatus.Paid);
    }

    public Result MarkAsPaidRequiringFulfillment(Guid providerId, string recipientReference, string? additionalDetail, Guid walletId)
    {
        if (!RequiresFulfillment)
        {
            return Result.Failure(TransactionErrors.FulfilmentNotApplicable(Type));
        }

        Result result = MarkAsPaid();
        if (result.IsFailure)
        {
            return result;
        }
        Raise(new TransactionRequiresFulfillmentDomainEvent(Id, providerId, Type, Amount, recipientReference, additionalDetail, IdempotencyKey, walletId));
        return Result.Success();
    }

    /// <summary>
    /// Fulfillment service has been invoked. Not applicable to WalletFunding/WalletRefund.
    /// </summary>
    public Result MarkAsProcessing()
    {
        if (!RequiresFulfillment)
        {
            return Result.Failure(new DomainError("400", "Transaction.RefundExceedsOriginalAmount Refund amount cannot exceed the original transaction amount.", ErrorType.Failure));
        }

        if (Status != TransactionStatus.Paid)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Processing}.", ErrorType.Failure));
        }

        return Transition(TransactionStatus.Processing);
    }

    public Result MarkAsCompleted()
    {
        bool validFromCurrentState = RequiresFulfillment
            ? Status == TransactionStatus.Processing
            : Status == TransactionStatus.Paid;

        if (!validFromCurrentState)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Completed}.", ErrorType.Failure));
        }

        return Transition(TransactionStatus.Completed);
    }

    /// <summary>
    /// Fulfillment failed after retries exhausted (PRD §5.3). Reconciliation picks this
    /// up afterward to decide whether to auto-refund — that decision happens outside
    /// this aggregate, via a separate MarkAsRefunded call once reconciliation runs.
    /// </summary>
    public Result MarkAsFailed(string reason)
    {
        if (Status != TransactionStatus.Paid && Status != TransactionStatus.Processing)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Failed}.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Failed}.", ErrorType.Failure));
        }

        FailureReason = reason;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        Status = TransactionStatus.Failed;

        Raise(new TransactionFailedDomainEvent(Id, reason));

        return Result.Success();
    }

    /// <summary>
    /// Provider reversed the payment (PRD §5.4). Deliberately blocked once the
    /// transaction reached Completed — per §5.4, a reversal on an already-fulfilled
    /// transaction is "flag for manual admin review," not an automatic state change.
    /// That review is an admin-dashboard workflow, not a Transaction method.
    /// </summary>
    public Result MarkAsReversed()
    {
        if (Status is TransactionStatus.Completed or TransactionStatus.Refunded or TransactionStatus.Reversed)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Reversed}.", ErrorType.Failure));
        }

        return Transition(TransactionStatus.Reversed);
    }

    /// <summary>
    /// PRD §4.10: "Idempotent — re-triggering a refund for an already-refunded
    /// transaction is a no-op," and "refund amounts are capped at the original
    /// transaction amount — refunding more is a critical validation error."
    /// </summary>
    public Result MarkAsRefunded(Money refundAmount)
    {
        if (Status == TransactionStatus.Refunded)
        {
            return Result.Success();
        }

        if (Status is TransactionStatus.Pending or TransactionStatus.Reversed)
        {
            return Result.Failure(new DomainError("400", $"Transaction.InvalidTransition Cannot transition from {Status} to {TransactionStatus.Refunded}.", ErrorType.Failure));
        }

        if (!Amount.IsGreaterThanOrEqualTo(refundAmount))
        {
            return Result.Failure(new DomainError("400", "ransaction.RefundExceedsOriginalAmount Refund amount cannot exceed the original transaction amount..", ErrorType.Failure));
        }

        return Transition(TransactionStatus.Refunded);
    }

    private Result Transition(TransactionStatus newStatus)
    {
        TransactionStatus previous = Status;
        Status = newStatus;
        UpdatedAtUtc =  DateTimeOffset.Now;

        Raise(new TransactionStatusChangedDomainEvent(Id, previous, newStatus));

        return Result.Success();
    }
}
