using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Payments;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Ledger.Application.PostWalletFunding;

namespace VertexPay.Modules.Ledger.Application.IntegrationEventHandlers;

public sealed class PaymentConfirmedIntegrationHandler
{
    private readonly PostWalletFundingHandler _handler;
    private readonly IEventBus _eventBus;

    public PaymentConfirmedIntegrationHandler(PostWalletFundingHandler handler, IEventBus eventBus)
    {
        _handler = handler;
        _eventBus = eventBus;      
    }

    public async Task Handle(PaymentConfirmedIntegrationEvent payment, CancellationToken cancellationToken)
    {
        var cmd = new PostWalletFundingCommand(payment.TransactionId, payment.WalletId, payment.Amount, payment.Currency);
        Result result = await _handler.Handle(cmd, cancellationToken);

        if (result.IsSuccess)
        {
            await _eventBus.PublishAsync(new WalletCredited(payment.WalletId, payment.UserId,payment.Amount, payment.Currency, payment.ConfirmedAt), cancellationToken);
        }
        else
        {
            await _eventBus.PublishAsync(new WalletCreditedFailed(payment.WalletId, payment.UserId, payment.Amount, payment.Currency, payment.ConfirmedAt), cancellationToken);
        }
    }
}
