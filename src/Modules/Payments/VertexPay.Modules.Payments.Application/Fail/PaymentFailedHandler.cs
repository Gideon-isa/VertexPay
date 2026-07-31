using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Payments.Domain.DomainEvents;

namespace VertexPay.Modules.Payments.Application.Fail;

internal sealed class PaymentFailedHandler
{
    private readonly IEventBus _eventBus;

    public PaymentFailedHandler(IEventBus eventBus) => _eventBus = eventBus;

    public async Task Handle(PaymentFailedDomainEvent evt, CancellationToken ct)
    {
        await _eventBus.PublishAsync(new PaymentFailed(
            evt.TransactionId, evt.PaymentId, evt.Reason, evt.OccurredAt), ct);
    }
}
