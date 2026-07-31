using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Payments.Domain.DomainEvents;

/// <summary>
/// PaymentInitiated and PaymentConfirmed map directly onto the event-bus table in PRD
/// §4.8 — unlike Wallet/Ledger's events, these genuinely originate from this aggregate.
/// PaymentFailed and PaymentReversed aren't on that table explicitly, but the Transaction
/// Engine needs something to react to in order to call Transaction.Fail()/MarkReversed(),
/// so they exist as this module's own internal events regardless.
/// </summary>
public sealed class PaymentConfirmedDomainEvent : DomainEvent
{
    public PaymentConfirmedDomainEvent(Guid paymentId, Guid transactionId, Money amount)
    {
        PaymentId = paymentId;
        TransactionId = transactionId;
        Amount = amount;
    }
    public Guid PaymentId { get; init; }
    public Guid TransactionId { get; init; }
    public Money Amount { get; init; }

}
