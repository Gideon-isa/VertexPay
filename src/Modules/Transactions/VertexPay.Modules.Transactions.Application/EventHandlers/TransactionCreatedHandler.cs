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
