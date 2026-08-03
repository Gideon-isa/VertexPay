using VertexPay.Common.Messages.Fulfillment;
using VertexPay.Modules.Transactions.Application.MarkTransactionFailed;

namespace VertexPay.Modules.Transactions.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class FulfillmentFailedIntegrationHandler(MarkTransactionFailedHandler markFailedHandler)
{
    public async Task Handle(FulfillmentFailed evt, CancellationToken ct)
    {
        // Arrives only AFTER UtilityVending's own retries are exhausted
        // (PRD §4.7's exponential backoff) — this is the terminal failure signal,
        // not a per-attempt one.
        await markFailedHandler.Handle(new MarkTransactionFailedCommand(evt.TransactionId, evt.Reason), ct);
    }
}

