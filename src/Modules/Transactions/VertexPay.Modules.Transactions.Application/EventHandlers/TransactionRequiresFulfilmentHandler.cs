using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Transactions;
using VertexPay.Modules.Transactions.Domain.DomainEvents;

namespace VertexPay.Modules.Transactions.Application.EventHandlers;

internal sealed class TransactionRequiresFulfilmentHandler(IEventBus eventBus)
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
