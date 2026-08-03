using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Transactions;
using VertexPay.Modules.Transactions.Domain.DomainEvents;

namespace VertexPay.Modules.Transactions.Application.EventHandlers;

internal sealed class TransactionCreatedHandler(IEventBus eventBus)
{
    public async Task Handle(TransactionCreatedDomainEvent evt, CancellationToken cancelToken)
    {
        // Maps directly onto PRD §4.8's TransactionCreated row. Payment module's
        // TransactionCreatedIntegrationHandler (built last message) subscribes here.
        await eventBus.PublishAsync(new TransactionCreatedIntegrationEvent(
            evt.Id, 
            evt.OccurredAt,
            evt.TransactionId, 
            evt.Type.ToString(), 
            evt.UserId,
            evt.Amount.Amount, 
            evt.Amount.Currency.ToString(), 
            evt.CreatedAt), cancelToken);
    }
}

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

internal sealed class TransactionReuiresFulfilmentHandler(IEventBus eventBus)
{
    public async Task Handle(TransactionRequiresFulfillmentDomainEvent evt, CancellationToken cancelToken)
    {
        await eventBus.PublishAsync(new FulfillmentRequested(
            evt.Id,
            evt.OccurredAt,
            evt.TransactionId,
            evt.WalletId,
            evt.ProviderId,
            evt.TransactionType.ToString(),
            evt.RecipientReference,
            evt.Money.Amount,
            evt.Money.Currency.ToString(),
            evt.Idempotency.Value,
            evt.OccurredAt), cancelToken);
    }
}
