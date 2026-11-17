using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Transactions;
using VertexPay.Modules.Transactions.Domain.DomainEvents;

namespace VertexPay.Modules.Transactions.Application.EventHandlers;

internal sealed class TransactionFailedHandler(IEventBus eventBus)
{
    public async Task Handle(TransactionFailedDomainEvent evt, CancellationToken cancelToken)
    {
        // Per the XML comment on this event in your domain layer: RefundTriggered
        // isn't knowable yet at this point. We publish false here as the honest
        // default — Reconciliation module is what actually sets this flag true
        // later, on a SEPARATE event/update, not by editing this one.
        await eventBus.PublishAsync(new TransactionFailed(evt.Id, evt.OccurredAt,
            evt.TransactionId, evt.Reason, refundTriggered: false, DateTimeOffset.Now), cancelToken);
    }
}
