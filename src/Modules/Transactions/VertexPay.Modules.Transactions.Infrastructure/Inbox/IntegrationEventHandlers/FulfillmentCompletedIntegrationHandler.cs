using VertexPay.Common.Messages.Fulfillment;
using VertexPay.Modules.Transactions.Application.MarkTransactionCompleted;

namespace VertexPay.Modules.Transactions.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class FulfillmentCompletedIntegrationHandler(MarkTransactionCompletedHandler markCompletedHandler)
{
    public async Task Handle(FulfillmentCompleted evt, CancellationToken cancelToken)
    {
        await markCompletedHandler.Handle(new MarkTransactionCompletedCommand(evt.TransactionId), cancelToken);
    }
}

