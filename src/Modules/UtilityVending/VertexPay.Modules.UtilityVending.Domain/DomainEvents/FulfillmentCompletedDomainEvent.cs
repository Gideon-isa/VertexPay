using VertexPay.Common.Domain;
using VertexPay.Modules.UtilityVending.Domain.Entities;

namespace VertexPay.Modules.UtilityVending.Domain.DomainEvents;

/// <summary>
/// These map directly onto FulfillmentCompleted/FulfillmentFailed in the PRD §4.8 event
/// bus table — this aggregate is one of the few whose own domain events are exactly the
/// integration events other modules subscribe to (Reconciliation, Notifications).
/// </summary>
public sealed class FulfillmentCompletedDomainEvent(Guid FulfillmentRecordId, Guid TransactionId, FulfillmentResult Result) : DomainEvent
{
    public Guid FulfillmentRecordId { get; set; } = FulfillmentRecordId;
    public Guid TransactionId { get; set; } = TransactionId;
    public FulfillmentResult Result { get; set; } = Result;
}
