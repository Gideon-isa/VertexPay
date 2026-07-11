using System.Data.Common;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using VertexPay.Common.Domain.Data;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Serializer;
using VertexPay.Common.Messages.Users;
using VertexPay.Modules.Ledger.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Inbox.IntegrationEventHandlers;

public sealed class UserRegisteredIntegrationHandler
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public UserRegisteredIntegrationHandler(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task Handle(UserRegisterdIntegrationEvent userRegistered)
    {
        await using DbConnection connection = await _dbConnectionFactory.OpenConnectionAsync();


        var inboxMessage = new InboxMessage
        {
            Id = userRegistered.Id,
            Type = userRegistered.GetType().Name,
            Content = JsonConvert.SerializeObject(userRegistered, SerializerSettings.Instance),
            OccurredOnUtc = userRegistered.OccurredOnUtc
        };

        const string sql = InboxSql.InserInboxMessage;

        _ = await connection.ExecuteAsync(sql, inboxMessage);

    }
}
