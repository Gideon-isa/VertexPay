using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Transactions;

public sealed record TransactionFailed : IntegrationEvent
{
    public Guid TransactionId { get; init; }
    public string Reason { get; init; }
    public bool RefundTriggered { get; init; }
    public DateTimeOffset FailedAt { get; init; }

    public TransactionFailed(Guid id, DateTimeOffset occuredAt, Guid transactionId, string reason, bool refundTriggered, DateTimeOffset failedAt)
        : base(id, occuredAt)
    {
        TransactionId = transactionId;
        Reason = reason;
        RefundTriggered = refundTriggered;
        FailedAt = failedAt;    
    }
}
    
