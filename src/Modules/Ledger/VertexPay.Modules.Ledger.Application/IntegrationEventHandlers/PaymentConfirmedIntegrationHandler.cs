using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Payments;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Ledger.Application.PostWalletFunding;
using VertexPay.Modules.Ledger.Domain.Abstractions;
using Wolverine.Attributes;

namespace VertexPay.Modules.Ledger.Application.IntegrationEventHandlers;

[WolverineIgnore]
public sealed class PaymentConfirmedIntegrationHandler
{
    private readonly PostWalletFundingHandler _handler;
    private readonly IEventBus _eventBus;
    private readonly IWalletIdReader _walletIdReader;

    public PaymentConfirmedIntegrationHandler(PostWalletFundingHandler handler, IEventBus eventBus, IWalletIdReader walletIdReader)
    {
        _handler = handler;
        _eventBus = eventBus; 
        _walletIdReader = walletIdReader;
    }

    public async Task Handle(PaymentConfirmedIntegrationEvent payment, CancellationToken cancelToken)
    {
        Result<Guid> walletIdResult = await _walletIdReader.GetWalletIdByUserIdAsync(payment.UserId, cancelToken);
        if (walletIdResult.IsFailure)
        {
            return;
        }

        var cmd = new PostWalletFundingCommand(payment.TransactionId, walletIdResult.Value, payment.Amount, payment.Currency);
        Result result = await _handler.Handle(cmd, cancelToken);

        if (result.IsSuccess)
        {
            await _eventBus.PublishAsync(new WalletCredited(walletIdResult.Value, payment.UserId, payment.Amount, payment.Currency, payment.ConfirmedAt), cancelToken);
        }
        else
        {
            await _eventBus.PublishAsync(new WalletCreditedFailed(walletIdResult.Value, payment.UserId, payment.Amount, payment.Currency, payment.ConfirmedAt), cancelToken);
        }
    }
}
