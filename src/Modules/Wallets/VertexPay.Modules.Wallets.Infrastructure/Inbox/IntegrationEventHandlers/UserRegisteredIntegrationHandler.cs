using System.Data.Common;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Serializer;
using VertexPay.Common.Messages.Users;

namespace VertexPay.Modules.Wallets.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class UserRegisteredIntegrationHandler(IDbConnectionFactory dbConnectionFactory) 
{
    public async Task Handle(UserRegisteredIntegrationEvent userRegistered)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();


        var inboxMessage = new InboxMessage
        {
            Id = userRegistered.Id,
            Type = userRegistered.GetType().Name,
            Content = JsonConvert.SerializeObject(userRegistered, SerializerSettings.Instance),
            OccurredAt = userRegistered.OccurredAt
        };

        const string sql = InboxSql.InserInboxMessage;

        _ = await connection.ExecuteAsync(sql, inboxMessage);
    }
}
