using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Common.Messages.Transactions;
using VertexPay.Modules.Ledger.Application.PostVendingTransaction;
using VertexPay.Modules.Ledger.Domain.Errors;

namespace VertexPay.Modules.Ledger.Application.IntegrationEventHandlers;

public sealed class VendingRequestedIntegrationHandler
{
    private readonly PostVendingTransactionHandler _handler;
    private readonly IEventBus _eventBus;

    public VendingRequestedIntegrationHandler(PostVendingTransactionHandler handler, IEventBus eventBus)
    {
        _handler = handler;
        _eventBus = eventBus;
    }

    public async Task Handle(FulfillmentRequested requested, CancellationToken cancelToken)
    {

        var cmd = new PostVendingTransactionCommand(requested.TransactionId, requested.WalletId, requested.ProviderId, requested.Type, requested.Amount, requested.Currency);

        Result result = await _handler.Handle(cmd, cancelToken);

        if (result.IsSuccess)
        {
            await _eventBus.PublishAsync(new VendingLedgerPosted(requested.TransactionId, requested.RequestedAt), cancelToken);
        }
        else
        {
            await _eventBus.PublishAsync(new VendingLedgerPostingFailed(requested.TransactionId, result.Error.ToString(), result.Error.Description, requested.RequestedAt), cancelToken);
        }
    }
}
