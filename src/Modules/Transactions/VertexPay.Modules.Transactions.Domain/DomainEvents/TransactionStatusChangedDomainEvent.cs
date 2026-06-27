using VertexPay.Common.Domain;
using VertexPay.Modules.Transactions.Domain.Enum;

namespace VertexPay.Modules.Transactions.Domain.DomainEvents;

public sealed partial class TransactionCreatedDomainEvent
{
    /// <summary>
    /// Generic transition event for Paid/Processing/Completed/Reversed/Refunded. The PRD's
    /// §4.8 table doesn't define dedicated bus events for these — Completed, for instance,
    /// is something other modules infer from FulfillmentCompleted/WalletCredited, not a
    /// named Transaction event of its own. This event is for in-process subscribers
    /// (audit logging, the admin dashboard's live view) — don't assume it's also wire format
    /// for the integration bus.
    /// </summary>
    public sealed class TransactionStatusChangedDomainEvent(
        Guid TransactionId, TransactionStatus PreviousStatus, TransactionStatus NewStatus) : DomainEvent
    {
        public Guid TransactionId { get; set; } = TransactionId;
        public TransactionStatus PreviousStatus { get; set; } = PreviousStatus;
        public TransactionStatus NewStatus { get; set; } = NewStatus;
    }

}
