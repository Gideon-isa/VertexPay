using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Payments.Domain.Abstractions;
using VertexPay.Modules.Payments.Domain.DomainEvents;

namespace VertexPay.Modules.Payments.Application.Confirm;

internal sealed class PaymentConfirmedDomainEventHandler(ITransactionUserReader transactionUserReader, IEventBus eventBus)
{

    public async Task Handle(PaymentConfirmedDomainEvent evt, CancellationToken cancelToken)
    {
        // THIS is what Ledger's PaymentConfirmedIntegrationHandler (built two
        // messages ago) is subscribed to. The chain finally connects here:
        // Payment.MarkSuccess() → this handler → PaymentConfirmed integration event
        // → Ledger posts the wallet-funding LedgerTransaction.

        Result<Guid> transactionResult = await transactionUserReader.GetUserIdAsync(evt.TransactionId, cancelToken);
        if (transactionResult.IsFailure)
        {
            // Should be unreachable — a Payment always originates from a real
            // Transaction — but defensively fail rather than publish a broken event
            throw new Exception(transactionResult.Error.ToString());
        }
        await eventBus.PublishAsync(new PaymentConfirmedIntegrationEvent(
            evt.TransactionId, 
            evt.PaymentId, 
            evt.Amount.Amount, 
            transactionResult.Value,
            evt.Amount.Currency.ToString(), 
            evt.OccurredAt), cancelToken);
    }
}
