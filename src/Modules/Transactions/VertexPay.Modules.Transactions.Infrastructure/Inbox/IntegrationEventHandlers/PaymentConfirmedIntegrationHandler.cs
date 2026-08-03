using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Transactions.Application.MarkTransactionPaid;

namespace VertexPay.Modules.Transactions.Infrastructure.Inbox.IntegrationEventHandlers;

internal sealed class PaymentConfirmedIntegrationHandler(
    MarkTransactionPaidHandler markTransactionPaidHandler)
{
    public async Task Handle(PaymentConfirmedIntegrationEvent evt, CancellationToken cancelToken)
    {
        await markTransactionPaidHandler.Handle(new MarkTransactionPaidCommand(evt.TransactionId), cancelToken);
    }
}

