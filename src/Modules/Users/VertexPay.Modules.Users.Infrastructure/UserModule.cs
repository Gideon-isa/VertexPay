using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using VertexPay.Common.Application.Authorization;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Users.Application;
using VertexPay.Modules.Users.Application.Abstractions.Data;
using VertexPay.Modules.Users.Application.Abstractions.Identity;
using VertexPay.Modules.Users.Application.Abstractions.Queries;
using VertexPay.Modules.Users.Domain.Repositories;
using VertexPay.Modules.Users.Infrastructure.Authorization;
using VertexPay.Modules.Users.Infrastructure.Database;
using VertexPay.Modules.Users.Infrastructure.Identity;
using VertexPay.Modules.Users.Infrastructure.Messaging;
using VertexPay.Modules.Users.Infrastructure.Outbox;
using VertexPay.Modules.Users.Infrastructure.Persistence.Queries;
using VertexPay.Modules.Users.Infrastructure.Persistence.Respositories;

namespace VertexPay.Modules.Users.Infrastructure;

public static class UserModule
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public static IServiceCollection AddUsersModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDomainEventHandlers();
        services.AddIntegrationEventHandlers();

        services.AddInfrastructure(configuration);

        services.AddSingleton<IModuleMessagingConfiguration, UsersModuleMessagingConfiguration>();

        services.AddEndpoints(Presentation.UserPresentationAssemblyReference.PresentationAssembly);

        return services;

    }

    #region Private Method
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "<Pending>")]
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPermissionService, PermissionService>();
        services.Configure<KeyCloakOptions>(configuration.GetSection("Users:KeyCloak"));
        services.AddTransient<KeyCloakAuthDelegatingHandler>();
        services.AddHttpClient<KeyCloakClient>((serviceProvider, httpClient) =>
        {
            KeyCloakOptions keyCloakOptions = serviceProvider
            .GetRequiredService<IOptions<KeyCloakOptions>>().Value;

            httpClient.BaseAddress = new Uri(keyCloakOptions.AdminUrl);
        }).AddHttpMessageHandler<KeyCloakAuthDelegatingHandler>();

        services.AddTransient<IIdentityProviderService, IdentityProviderService>();

        services.AddDbContext<UsersDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Users))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserQuery, UserQuery>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UsersDbContext>());
        services.Configure<Outbox.OutboxOptions>(configuration.GetSection("Users:Outbox"));
        services.ConfigureOptions<ConfigureProcessOutboxJob>();
    }


    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = UserApplicationAssemblyReference.ApplicationAssembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))
            .ToArray();

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);

            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotenntHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);
            services.Decorate(domainEventHandler, closedIdempotenntHandler);
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "<Pending>")]
    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {
        //Type[] integrationEventHandlers = Presentation.UserPresentationAssemblyReference.ApplicationAssembly
        //    .GetTypes()
        //    .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)))
        //    .ToArray();

        //foreach (Type integrationEventHandler in integrationEventHandlers)
        //{
        //    services.TryAddScoped(integrationEventHandler);

        //    Type integrationEvent = integrationEventHandler
        //        .GetInterfaces()
        //        .Single(i => i.IsGenericType)
        //        .GetGenericArguments()
        //        .Single();

        //    Type closedIdempotentHandler =
        //        typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

        //    services.Decorate(integrationEventHandler, closedIdempotentHandler);
        //}
    }
    #endregion
}
