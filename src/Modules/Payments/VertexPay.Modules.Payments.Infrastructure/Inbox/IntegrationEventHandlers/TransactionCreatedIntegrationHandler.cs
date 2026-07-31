using System.Data.Common;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Serializer;
using VertexPay.Common.Messages.Transactions;

namespace VertexPay.Modules.Payments.Infrastructure.Inbox.IntegrationEventHandlers;

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Info Code Smell", "S1135:Track uses of \"TODO\" tags", Justification = "<Pending>")]
/// <summary>
/// Reacts to Transactions module creating a new WalletFunding transaction.
/// This is what kicks off InitiatePaymentHandler in the asynchronous-event flow.
/// (Alternative: Transactions could call InitiatePaymentHandler synchronously
/// in-process since the user is waiting for a checkout URL — your call which
/// shape fits your API's actual request/response needs better.)
/// </summary>
public sealed class TransactionCreatedIntegrationHandler(IDbConnectionFactory dbConnectionFactory) 
{
    // TODO: A Synchronous call from the Transaction module to iniitate the payment checkout
    public async Task Handle(TransactionCreatedIntegrationEvent userRegistered)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        var inboxMessage = new InboxMessage
        {
            Id = userRegistered.Id,
            Type = userRegistered.GetType().Name,
            Content = JsonConvert.SerializeObject(userRegistered, SerializerSettings.Instance),
            OccurredAt = userRegistered.OccurredAt
        };

        const string sql = InboxSql.InsertInboxMessage;

        _ = await connection.ExecuteAsync(sql, inboxMessage);
    }
}
