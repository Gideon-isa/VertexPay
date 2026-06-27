using VertexPay.Common.Domain;

namespace VertexPay.Modules.UtilityVending.Domain.DomainEvents;

public sealed class FulfillmentFailedDomainEvent(Guid FulfillmentRecordId, Guid TransactionId, string Reason, int RetryCount) : DomainEvent
{
    public Guid FulfillmentRecordId { get; set; } = FulfillmentRecordId;
    public Guid TransactionId { get; set; } = TransactionId;
    public string Reason { get; set; } = Reason;
    public int RetryCount { get; set; } = RetryCount;

}
