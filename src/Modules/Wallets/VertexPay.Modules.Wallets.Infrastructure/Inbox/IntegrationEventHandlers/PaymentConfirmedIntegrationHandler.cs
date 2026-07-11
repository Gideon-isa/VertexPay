using System.Data.Common;
using Dapper;
using Newtonsoft.Json;
using VertexPay.Common.Domain.Data;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Serializer;
using VertexPay.Common.Messages.Payments;
using VertexPay.Modules.Wallets.Infrastructure.Inbox;

namespace VertexPay.Modules.Wallets.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class PaymentConfirmedIntegrationHandler
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public PaymentConfirmedIntegrationHandler(IDbConnectionFactory dbConnectionFactory)
    {

        _dbConnectionFactory = dbConnectionFactory;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public async Task Handle(PaymentConfirmedIntegrationEvent paymentEvent)
    {
        await using DbConnection connection = await _dbConnectionFactory.OpenConnectionAsync();
        var inboxMessage = new InboxMessage
        {
            Id = paymentEvent.Id,
            Type = paymentEvent.GetType().Name,
            Content = JsonConvert.SerializeObject(paymentEvent, SerializerSettings.Instance),
            OccurredOnUtc = paymentEvent.OccurredOnUtc,
        };

        string sql = InboxSql.InserInboxMessage;

        _ = await connection.ExecuteAsync(sql, inboxMessage);

        //var cmd = new PostWalletFundingCommand(paymentEvent.TransactionId, paymentEvent.WalletId, paymentEvent.Amount, paymentEvent.Currency);
        //Result result = await _handler.Handle(cmd, cancellationToken);

        //if (result.IsSuccess)
        //{
        //    await _eventBus.PublishAsync(new WalletCredited(paymentEvent.WalletId, paymentEvent.UserId,paymentEvent.Amount, paymentEvent.Currency, paymentEvent.ConfirmedAt), cancellationToken);
        //}
        //else
        //{
        //    await _eventBus.PublishAsync(new WalletCreditedFailed(paymentEvent.WalletId, paymentEvent.UserId, paymentEvent.Amount, paymentEvent.Currency, paymentEvent.ConfirmedAt), cancellationToken);
        //}
    }
}
