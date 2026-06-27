using VertexPay.Common.Domain;

namespace VertexPay.Modules.Transactions.Domain.DomainEvents;

public sealed partial class TransactionCreatedDomainEvent
{
    /// <summary>
    /// Maps directly to the "TransactionFailed" entry in §4.8 — except RefundTriggered.
    /// That field isn't knowable here: at the moment a transaction fails, Reconciliation
    /// hasn't decided yet whether a refund will be auto-triggered. Whatever publishes this
    /// domain event onto the actual RabbitMQ bus needs to enrich it with that flag once
    /// known, rather than reading it off this event.
    /// </summary>
    public sealed class TransactionFailedDomainEvent(Guid TransactionId, string Reason) : DomainEvent
    {
        public Guid TransactionId { get; set; } = TransactionId;
        public string Reason { get; set; } = Reason;
    }

}
