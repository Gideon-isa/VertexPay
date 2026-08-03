using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Modules.Ledger.Application.Abstractions.Data;
using VertexPay.Modules.Ledger.Application.Abstractions.Queries;
using VertexPay.Modules.Ledger.Domain.Repositories;
using VertexPay.Modules.Ledger.Infrastructure.Database;
using VertexPay.Modules.Ledger.Infrastructure.Inbox;
using VertexPay.Modules.Ledger.Infrastructure.Messaging;
using VertexPay.Modules.Ledger.Infrastructure.Outbox;
using VertexPay.Modules.Ledger.Infrastructure.Persistence.Queries;
using VertexPay.Modules.Ledger.Infrastructure.Persistence.Repositories;

namespace VertexPay.Modules.Ledger.Infrastructure;

public static class LedgerModule
{
    public static IServiceCollection AddLedgerModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers();
        services.AddSingleton<IModuleMessagingConfiguration, LedgerModuleMessagingConfiguration>();
        return services;
    }

    #region Private Method
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string databaseConnectionString = configuration.GetConnectionString("Database")!;
        services.AddDbContext<LedgerDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(databaseConnectionString, npgsqlOptionsAction =>
            {
                npgsqlOptionsAction.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Ledger);
            })
            .AddInterceptors(serviceProvider.GetRequiredService<InsertOutboxMessagesInterceptor>())
            .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<ICommissionPolicyRepository, CommissionPolicyRespository>();
        services.AddScoped<ILedgerRepository, LedgerRepository>();
        services.AddScoped<ILedgerQuery, LedgerQuery>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<LedgerDbContext>());

        services.Configure<OutboxOptions>(configuration.GetSection("Ledger:Outbox"));
        services.Configure<InboxOptions>(configuration.GetSection("Ledger:Inbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.ConfigureOptions<ConfigureProcessInboxJob>();
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = [.. Application.LedgerApplicationAssemblyReference.ApplicationAssembly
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
        Type[] integrationEventHandlers = Presentation.LedgerPresentaionAssemblyReference.PresentationAssembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)))
            .ToArray();

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            services.TryAddScoped(integrationEventHandler);

            Type integrationEvent = integrationEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler =
                typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

            services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }
    #endregion
}
