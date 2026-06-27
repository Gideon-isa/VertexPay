using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.UtilityVending.Domain.DomainEvents;
using VertexPay.Modules.UtilityVending.Domain.Enums;

namespace VertexPay.Modules.UtilityVending.Domain.Entities;

/// <summary>
/// The provider's response to a fulfillment attempt (PRD §4.6 result schema). Different
/// utility types return different shapes — airtime typically has no token, electricity
/// always does, cable TV has neither but confirms activation — so Token and
/// ActivationCode are both optional. RawPayload keeps the full provider response for
/// audit/dispute purposes even though only a few fields are surfaced as typed data.
/// </summary>
public class FulfillmentRecord : AggregateRoot<Guid>
{
    private FulfillmentRecord()
    {
        // EF Core
    }

    private FulfillmentRecord(Guid id, Guid transactionId, Guid providerId, UtilityType type, DateTime createdAtUtc)
        : base(id)
    {
        TransactionId = transactionId;
        ProviderId = providerId;
        Type = type;
        Status = FulfillmentStatus.Pending;
        RetryCount = 0;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid TransactionId { get; private set; }

    public Guid ProviderId { get; private set; }

    public UtilityType Type { get; private set; }

    public FulfillmentStatus Status { get; private set; }

    public FulfillmentResult? ProviderResult { get; private set; }

    public string? FailureReason { get; private set; }

    /// <summary>
    /// Total attempts made so far, including the first. The "max 3 attempts" cap (§4.7)
    /// is a Provider Integration retry-policy concern, not enforced here — this aggregate
    /// just records how many happened; deciding whether to try again is the caller's job.
    /// </summary>
    public int RetryCount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Result<FulfillmentRecord> Create(Guid transactionId, Guid providerId, UtilityType type)
    {
        if (transactionId == Guid.Empty)
        {
            return Result.Failure<FulfillmentRecord>(new DomainError("400", "Fulfillment.InvalidTransactionId, A fulfillment record must be linked to a valid transaction.", ErrorType.Failure));
        }

        if (providerId == Guid.Empty)
        {
            return Result.Failure<FulfillmentRecord>(new DomainError("400", "Fulfillment.InvalidProviderId A fulfillment record must be linked to a valid provider.", ErrorType.Failure));
        }

        var record = new FulfillmentRecord
        {
            Id = Guid.NewGuid(),
            TransactionId = transactionId,
            ProviderId = providerId,
            Type = type,
            CreatedAtUtc = DateTime.UtcNow,
            RetryCount = 1 // creation IS the first attempt
        };

        return record;
    }

    /// <summary>
    /// Call before each retry beyond the first, so RetryCount reflects total attempts
    /// made — not just failures.
    /// </summary>
    public void RecordRetryAttempt()
    {
        RetryCount++;
    }

    public Result Complete(FulfillmentResult providerResult)
    {
        if (Status != FulfillmentStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Fulfillment.InvalidTransition Cannot transition a fulfillment record from '{Status}' to '{FulfillmentStatus.Success}'.", ErrorType.Failure));
        }

        Status = FulfillmentStatus.Success;
        ProviderResult = providerResult;

        Raise(new FulfillmentCompletedDomainEvent(Id, TransactionId, providerResult));

        return Result.Success();
    }

    /// <summary>
    /// Called once the caller has decided no further retries will happen (whether
    /// because the cap was hit or the error was non-retryable) — see RetryCount remark.
    /// </summary>
    public Result Fail(string reason)
    {
        if (Status != FulfillmentStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Fulfillment.InvalidTransition Cannot transition a fulfillment record from '{Status}' to '{FulfillmentStatus.Success}'.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("400", "Fulfillment.FailureReasonRequired. A reason is required to mark a fulfillment as failed.", ErrorType.Failure));
        }

        Status = FulfillmentStatus.Failed;
        FailureReason = reason;

        Raise(new FulfillmentFailedDomainEvent(Id, TransactionId, reason, RetryCount));

        return Result.Success();
    }
}
