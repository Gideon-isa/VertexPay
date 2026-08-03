using VertexPay.Common.Messages.Refunds;
using VertexPay.Modules.Transactions.Application.MarkTransactionRefunded;

namespace VertexPay.Modules.Transactions.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class WalletRefundedIntegrationHandler(MarkTransactionRefundedHandler markRefundedHandler)
{
    public async Task Handle(WalletRefunded evt, CancellationToken ct)
    {
        await markRefundedHandler.Handle(
            new MarkTransactionRefundedCommand(evt.TransactionId, evt.Amount, evt.Currency), ct);
    }
}

