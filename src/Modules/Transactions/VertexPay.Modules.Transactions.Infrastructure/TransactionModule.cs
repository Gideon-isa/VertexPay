using System.Reflection;
using ImTools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain.Abstractions;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Transactions.Application;
using VertexPay.Modules.Transactions.Application.Abstractions.Data;
using VertexPay.Modules.Transactions.Application.CreateTransaction;
using VertexPay.Modules.Transactions.Application.FundWallet;
using VertexPay.Modules.Transactions.Application.MarkTransactionCompleted;
using VertexPay.Modules.Transactions.Application.MarkTransactionFailed;
using VertexPay.Modules.Transactions.Application.MarkTransactionPaid;
using VertexPay.Modules.Transactions.Application.MarkTransactionProcessing;
using VertexPay.Modules.Transactions.Application.MarkTransactionRefunded;
using VertexPay.Modules.Transactions.Application.MarkTransactionReversed;
using VertexPay.Modules.Transactions.Application.PurchaseUtility;
using VertexPay.Modules.Transactions.Domain.Repositories;
using VertexPay.Modules.Transactions.Infrastructure.Database;
using VertexPay.Modules.Transactions.Infrastructure.Inbox;
using VertexPay.Modules.Transactions.Infrastructure.Messaging;
using VertexPay.Modules.Transactions.Infrastructure.Outbox;
using VertexPay.Modules.Transactions.Infrastructure.Persistence;
using VertexPay.Modules.Transactions.Infrastructure.Persistence.Repositories;
using VertexPay.Modules.Transactions.Presentation;

namespace VertexPay.Modules.Transactions.Infrastructure;

public static class TransactionModule
{
    public static IServiceCollection AddTransactionModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers(); 
        services.AddSingleton<IModuleMessagingConfiguration, TransactionModuleMessagingConfiguration>();
        services.AddEndpoints(TransactionPresentationAssemblyReference.PresentationAssembly);

        return services;
    }

    #region Private Method
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string databaseConnectionString = configuration.GetConnectionString("Database")!;
        services.AddDbContext<TransactionDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(databaseConnectionString, npgsqlOptionsAction =>
            {
                npgsqlOptionsAction.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Transaction);
            })
            .AddInterceptors(serviceProvider.GetRequiredService<InsertOutboxMessagesInterceptor>())
            .UseSnakeCaseNamingConvention();
        });


        services.AddScoped<CreateTransactionHandler>();
        services.AddScoped<FundWalletHandler>();
        services.AddScoped<PurchaseUtilityHandler>();
        services.AddScoped<MarkTransactionPaidHandler>();
        services.AddScoped<MarkTransactionProcessingHandler>();
        services.AddScoped<MarkTransactionCompletedHandler>();
        services.AddScoped<MarkTransactionFailedHandler>();
        services.AddScoped<MarkTransactionReversedHandler>();
        services.AddScoped<MarkTransactionRefundedHandler>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TransactionDbContext>());
        services.AddScoped<IWalletIdReader, WalletModuleReader>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        services.Configure<OutboxOptions>(configuration.GetSection("Transactions:Outbox"));
        services.Configure<InboxOptions>(configuration.GetSection("Transactions:Inbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.ConfigureOptions<ConfigureProcessInboxJob>();
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = [.. TransactionApplicationAssemblyReference.ApplicationAssembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))];

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);
            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);
            services.Decorate(domainEventHandler, closedIdempotentHandler);
        }
    }

    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {

        Type[] integrationEventHandlers = GetTypeAssignableTo<IIntegrationEventHandler>(TransactionApplicationAssemblyReference.ApplicationAssembly);

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            services.TryAddScoped(integrationEventHandler);        
           
            Type integrationEvent = integrationEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);
            services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }

    private static Type[] GetTypeAssignableTo<TInterface>(params Assembly[] assemblies)
    {
        return assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsAssignableTo(typeof(TInterface)))
            .ToArray();
    }
    #endregion
}
