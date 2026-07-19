using System.Reflection;
using ImTools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Wallets.Application;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;
using VertexPay.Modules.Wallets.Application.GetWallet;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Infrastructure.Database;
using VertexPay.Modules.Wallets.Infrastructure.Inbox;
using VertexPay.Modules.Wallets.Infrastructure.Messaging;
using VertexPay.Modules.Wallets.Infrastructure.Outbox;
using VertexPay.Modules.Wallets.Infrastructure.Persistence.Queries;
using VertexPay.Modules.Wallets.Infrastructure.Persistence.Repositories;
using VertexPay.Modules.Wallets.Presentation;

namespace VertexPay.Modules.Wallets.Infrastructure;

public static class WalletModule
{
    public static IServiceCollection AddWalletModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers(); 
        services.AddSingleton<IModuleMessagingConfiguration, WalletModuleMessagingConfiguration>();
        services.AddEndpoints(WalletPresentaionAssemblyReference.PresentationAssembly);
        return services;
    }

    #region Private Method
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string databaseConnectionString = configuration.GetConnectionString("Database")!;
        services.AddDbContext<WalletDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(databaseConnectionString, npgsqlOptionsAction =>
            {
                npgsqlOptionsAction.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Wallet);
            })
            .AddInterceptors(serviceProvider.GetRequiredService<InsertOutboxMessagesInterceptor>())
            .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<WalletDbContext>());

        services.AddScoped<IWalletQuery, WalletQuery>();
        services.AddScoped<IWalletRepository, WalletRepository>();

        services.Configure<OutboxOptions>(configuration.GetSection("Wallet:Outbox"));
        services.Configure<InboxOptions>(configuration.GetSection("Wallet:Inbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.ConfigureOptions<ConfigureProcessInboxJob>();

    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = [.. WalletApplicationAssemblyReference.ApplicationAssembly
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

        Type[] integrationEventHandlers = GetTypeAssignableTo<IIntegrationEventHandler>(WalletApplicationAssemblyReference.ApplicationAssembly);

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
