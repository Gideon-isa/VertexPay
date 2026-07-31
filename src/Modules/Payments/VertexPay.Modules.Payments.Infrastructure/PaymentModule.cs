using System.Net.Http.Headers;
using System.Reflection;
using ImTools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Payments.Application;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Application.Abstractions.Data;
using VertexPay.Modules.Payments.Infrastructure.Database;
using VertexPay.Modules.Payments.Infrastructure.Gateways;
using VertexPay.Modules.Payments.Infrastructure.Gateways.Flutterwave;
using VertexPay.Modules.Payments.Infrastructure.Gateways.Paystack;
using VertexPay.Modules.Payments.Infrastructure.Inbox;
using VertexPay.Modules.Payments.Infrastructure.Messaging;
using VertexPay.Modules.Payments.Infrastructure.Outbox;
using VertexPay.Modules.Payments.Infrastructure.Security;
using VertexPay.Modules.Payments.Presentation;

namespace VertexPay.Modules.Payments.Infrastructure;

public static class PaymentModule
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers(); 
        services.AddSingleton<IModuleMessagingConfiguration, PaymentModuleMessagingConfiguration>();
        services.AddEndpoints(PaymentPresentationAssemblyReference.PresentationAssembly);

        services.AddPaystackClient(configuration)
                .AddFlutterwaveClient(configuration);
        return services;
    }

    #region Private Method
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string databaseConnectionString = configuration.GetConnectionString("Database")!;
        services.AddDbContext<PaymentDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(databaseConnectionString, npgsqlOptionsAction =>
            {
                npgsqlOptionsAction.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Payment);
            })
            .AddInterceptors(serviceProvider.GetRequiredService<InsertOutboxMessagesInterceptor>())
            .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PaymentDbContext>());

        services.Configure<OutboxOptions>(configuration.GetSection("Payments:Outbox"));
        services.Configure<InboxOptions>(configuration.GetSection("Payments:Inbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
        services.ConfigureOptions<ConfigureProcessInboxJob>();

        // Register EACH concrete verifier against the interface —
        // ASP.NET Core's DI container supports multiple registrations of the
        // same interface; IEnumerable<T> resolves ALL of them, not just the last one
        services.AddScoped<IWebhookSignatureVerifier, PaystackSignatureVerifier>();
        services.AddScoped<IWebhookSignatureVerifier, FlutterwaveSignatureVerifier>();
        services.AddScoped<IWebhookSignatureVerifier, StripeSignatureVerifier>();

        // The resolver itself — singleton is fine since it's stateless after construction
        services.AddScoped<IWebhookSignatureVerifierResolver, WebhookSignatureVerifierResolver>();

        services.AddScoped<IPaymentGatewayClientResolver, PaymentGatewayResolver>();
        services.AddScoped<IPaymentGatewayClient, PaystackGatewayClient>();
        services.AddScoped<IPaymentGatewayClient, FlutterwavePaymentGateway>();
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = [.. PaymentApplicationAssemblyReference.ApplicationAssembly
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

        Type[] integrationEventHandlers = GetTypeAssignableTo<IIntegrationEventHandler>(PaymentApplicationAssemblyReference.ApplicationAssembly);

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

    private static IServiceCollection AddPaystackClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PaystackOptions>(configuration.GetSection(PaystackOptions.Section));
        services.AddHttpClient<PaystackHttpClient>((sp, client) =>
        {
            PaystackOptions options = sp.GetRequiredService<IOptions<PaystackOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.SecretKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }

    private static IServiceCollection AddFlutterwaveClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FlutterwaveOptions>(configuration.GetSection(FlutterwaveOptions.Section));
        services.AddHttpClient<FlutterwaveHttpClient>((sp, client) =>
        {
            FlutterwaveOptions options = sp.GetRequiredService<IOptions<FlutterwaveOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.SecretKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }
    #endregion
}
