using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;
using VertexPay.Common.Application.Clock;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Serializer;
using VertexPay.Modules.Wallets.Application;
using VertexPay.Modules.Wallets.Presentation;

namespace VertexPay.Modules.Wallets.Infrastructure.Inbox;

internal sealed class ProcessInboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<InboxOptions> inboxOptions,
    ILogger<ProcessInboxJob> logger) : IJob
{
    private const string ModuleName = "Wallet";

    public async Task Execute(IJobExecutionContext context)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("{Module} - Beginning to process inbox messages", ModuleName);
        }

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        await using DbTransaction transaction = await connection.BeginTransactionAsync();

        IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction);

        foreach (InboxMessageResponse inboxMessage in inboxMessages)
        {
            Exception? exception = null;
            try
            {
                IIntegrationEvent integrationEvent = JsonConvert.DeserializeObject<IIntegrationEvent>(
                    inboxMessage.Content,
                    SerializerSettings.Instance)!;

                using IServiceScope scope = serviceScopeFactory.CreateScope();

                IEnumerable<IIntegrationEventHandler> handlers = IntegrationEventHandlersFactory.GetHandlers(
                    integrationEvent.GetType(),
                    scope.ServiceProvider,
                    WalletApplicationAssemblyReference.ApplicationAssembly);

                foreach (IIntegrationEventHandler integrationEventHandler in handlers)
                {
                    await integrationEventHandler.Handle(integrationEvent, context.CancellationToken);
                }
            }
            catch (Exception caughtException)
            {
                logger.LogError(
                    caughtException,
                    "{Module} - Exception while processing inbox message {MessageId}",
                    ModuleName,
                    inboxMessage.Id);

                exception = caughtException;
            }

            await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception);
            
        }

        await transaction.CommitAsync();

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("{Module} - Completed processing inbox messages", ModuleName);
        }
    }

    #region Private Method
    private async Task<IReadOnlyList<InboxMessageResponse>> GetInboxMessagesAsync(
        IDbConnection connection,
        IDbTransaction transaction)
    {
        string sql = InboxSql.GetInboxMessages;

        IEnumerable<InboxMessageResponse> inboxMessages = await connection.QueryAsync<InboxMessageResponse>(
           sql,
           new
           {
               Batch = inboxOptions.Value.BatchSize
           },
           transaction: transaction);

        return inboxMessages.AsList();
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0037:Use inferred member name", Justification = "<Pending>")]
    private async Task UpdateInboxMessageAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        InboxMessageResponse inboxMessage,
        Exception? exception)
    {
        string sql = InboxSql.UpdateInboxMessage;

        int rowsAffected = await connection.ExecuteAsync(
            sql,
            new
            {
                Id = inboxMessage.Id,
                ProcessedAt = dateTimeProvider.Now,
                Error = exception?.ToString()
            },
            transaction: transaction);

        Console.WriteLine(rowsAffected);
    }
    #endregion
}

