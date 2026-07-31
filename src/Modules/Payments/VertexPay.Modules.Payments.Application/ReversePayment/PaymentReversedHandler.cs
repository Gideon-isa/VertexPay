using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Payments.Domain.DomainEvents;

namespace VertexPay.Modules.Payments.Application.ReversePayment;

internal sealed class PaymentReversedHandler
{
    private readonly IEventBus _eventBus;

    public PaymentReversedHandler(IEventBus eventBus) => _eventBus = eventBus;

    public async Task Handle(PaymentReversedDomainEvent evt, CancellationToken ct)
    {
        // Transactions module needs this to decide the §5.4 branch: was
        // fulfillment already completed (→ flag for admin review) or not yet
        // (→ auto-cancel + reversal ledger entry)? That branching logic lives
        // in Transactions, not here — Payment only reports the fact.
        await _eventBus.PublishAsync(new PaymentReversed(
            evt.TransactionId, evt.PaymentId, evt.Amount.Amount, evt.Amount.Currency.ToString(), evt.OccurredAt), ct);
    }
}
