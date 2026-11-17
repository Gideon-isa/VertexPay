using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Infrastructure.Inbox;

namespace VertexPay.Modules.Transactions.Infrastructure.Inbox;

internal sealed class IdempotentIntegrationEventHandler<TIntegrationEvent>(
IIntegrationEventHandler<TIntegrationEvent> decorated,
IDbConnectionFactory dbConnectionFactory)
: IntegrationEventHandler<TIntegrationEvent>
where TIntegrationEvent : IIntegrationEvent
{
    public override async Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        var inboxMessageConsumer = new InboxMessageConsumer(integrationEvent.Id, decorated.GetType().Name);

        if (await InboxConsumerExistsAsync(connection, inboxMessageConsumer))
        {
            return;
        }

        await decorated.Handle(integrationEvent, cancellationToken);

        await InsertInboxConsumerAsync(connection, inboxMessageConsumer);
    }

    #region
    private static async Task<bool> InboxConsumerExistsAsync(
        DbConnection dbConnection,
        InboxMessageConsumer inboxMessageConsumer)
    {
        string sql = InboxSql.InboxConsumerExists;
        return await dbConnection.ExecuteScalarAsync<bool>(sql, inboxMessageConsumer);
    }

    private static async Task InsertInboxConsumerAsync(
        DbConnection dbConnection,
        InboxMessageConsumer inboxMessageConsumer)
    {
        string sql = InboxSql.InsertInboxConsumer;
        await dbConnection.ExecuteAsync(sql, inboxMessageConsumer);
    }
    #endregion
}




