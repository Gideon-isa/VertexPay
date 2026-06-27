using VertexPay.Common.Domain;

namespace VertexPay.Modules.Payments.Domain.DomainEvents;

/// <summary>
/// PaymentInitiated and PaymentConfirmed map directly onto the event-bus table in PRD
/// §4.8 — unlike Wallet/Ledger's events, these genuinely originate from this aggregate.
/// PaymentFailed and PaymentReversed aren't on that table explicitly, but the Transaction
/// Engine needs something to react to in order to call Transaction.Fail()/MarkReversed(),
/// so they exist as this module's own internal events regardless.
/// </summary>
public sealed class PaymentFailedDomainEvent(Guid PaymentId, Guid TransactionId, string Reason) : DomainEvent
{
    public Guid PaymentId { get; set; } = PaymentId;
    public Guid TransactionId { get; set; } = TransactionId;
    public string Reason { get; set; } = Reason;

}
