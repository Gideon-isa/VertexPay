using System.Reflection.Metadata;
using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Payments.Domain.DomainEvents;

namespace VertexPay.Modules.Payments.Application.Initiate;

internal sealed class PaymentInitiatedDomainEventHandler(IEventBus eventBus)
{
    public async Task Handle(PaymentInitiatedDomainEvent initiatedDomainEvent, CancellationToken cancelToken)
    {
        await eventBus.PublishAsync(new PaymentInitiated(
            initiatedDomainEvent.TransactionId, 
            initiatedDomainEvent.PaymentId,
            initiatedDomainEvent.Provider.ToString(),
            initiatedDomainEvent.Amount.Amount,
            initiatedDomainEvent.Amount.Currency.ToString(),
            initiatedDomainEvent.OccurredAt), cancelToken);
    }

}
