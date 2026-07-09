using System.Data;
using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Data;
using VertexPay.Common.Infrastructure.Outbox;

namespace VertexPay.Modules.Ledger.Infrastructure.Outbox;

internal sealed class IdempotentDomainEventHandler<TDomainEvent>(
    IDomainEventHandler<TDomainEvent> decorated, 
    IDbConnectionFactory dbConnectionFactory) 
    : DomainEventHandler<TDomainEvent> where TDomainEvent : IDomainEvent
{
    public override async Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        var outboxMessagConsumer = new OutboxMessageConsumer(domainEvent.Id, decorated.GetType().Name);

        if (await OutboxConsumerExistsAsync(connection, outboxMessagConsumer))
        {
            return;
        }
        await decorated.Handle(domainEvent, cancellationToken);
        await InsertOutboxConsumerAsync(connection, outboxMessagConsumer);
    }

    private static async Task InsertOutboxConsumerAsync(IDbConnection connection, OutboxMessageConsumer outboxMessagConsumer)
    {
        string sql = OutboxSql.InsertOutboxConsumerMessages;
        await connection.ExecuteAsync(sql, outboxMessagConsumer);
    }

    private static async Task<bool> OutboxConsumerExistsAsync(IDbConnection connection, OutboxMessageConsumer outboxMessagConsumer)
    {
        string sql = OutboxSql.OutboxConsumerMessagesExists;
        return await connection.ExecuteScalarAsync<bool>(sql, outboxMessagConsumer);
    }
}
