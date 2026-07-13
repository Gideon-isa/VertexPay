using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain;
using VertexPay.Common.Infrastructure.Outbox;

namespace VertexPay.Modules.Users.Infrastructure.Outbox;

internal sealed class IdempotentDomainEventHandler<TDomainEvent>(
    IDomainEventHandler<TDomainEvent> decorated,
    IDbConnectionFactory dbConnectionFactory)
    : DomainEventHandler<TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    public override async Task Handle(TDomainEvent domainEvent, CancellationToken cancelToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        var outboxMessageConsumer = new OutboxMessageConsumer(domainEvent.Id, decorated.GetType().Name);
        if (await OutboxConsumerExistsAsync(connection, outboxMessageConsumer))
        {
            return;
        }

        await decorated.Handle(domainEvent, cancelToken);
        await InsertOutboxConsumerAsync(connection, outboxMessageConsumer);
    }

    private static async Task<bool> OutboxConsumerExistsAsync(
        DbConnection dbConnection,
        OutboxMessageConsumer outboxMessageConsumer)
    {
        string sql = OutboxSql.OutboxConsumerMessagesExists;
        return await dbConnection.ExecuteScalarAsync<bool>(sql, outboxMessageConsumer);
    }

    private static async Task InsertOutboxConsumerAsync(
        DbConnection dbConnection,
        OutboxMessageConsumer outboxMessageConsumer)
    {
        string sql = OutboxSql.InsertOutboxConsumerMessages;
        await dbConnection.ExecuteAsync(sql, outboxMessageConsumer);
    }
}
