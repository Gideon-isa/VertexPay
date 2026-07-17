using System.Globalization;
using JasperFx.CodeGeneration.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Quartz;
using StackExchange.Redis;
using VertexPay.Common.Application.Clock;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain.Caching;
using VertexPay.Common.Infrastructure.Authentication;
using VertexPay.Common.Infrastructure.Authorization;
using VertexPay.Common.Infrastructure.Caching;
using VertexPay.Common.Infrastructure.Clock;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Common.Infrastructure.EventBus;
using VertexPay.Common.Infrastructure.Messaging;
using VertexPay.Common.Infrastructure.Outbox;
using Wolverine;
using Wolverine.FluentValidation;
using Wolverine.RabbitMQ;
using Wolverine.Runtime;

namespace VertexPay.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public static IServiceCollection AddCommonInfrastructure(
        this IServiceCollection services, 
        WebApplicationBuilder builder,
        string serviceName,
        RabbitMqSettings rabbitMqSettings,
        string databaseConnectionString,
        string redisConnectionString)
    {
        services.AddAuthenticationInternal();
        services.AddAuthorizationInternal();

        NpgsqlDataSource npgsqlDataSource = new NpgsqlDataSourceBuilder(databaseConnectionString).Build();
        services.TryAddSingleton(npgsqlDataSource);

        services.TryAddScoped<IDbConnectionFactory, DbConnectionFactory>();
        services.TryAddSingleton<InsertOutboxMessagesInterceptor>();
        services.TryAddSingleton<IDateTimeProvider, DateTimeProvider>();

        //services.AddQuartz();
        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        try
        {
            IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);

            services.TryAddSingleton(connectionMultiplexer);

            services.AddStackExchangeRedisCache(options =>
            options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer));
        }
        catch
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<ICacheService, CacheService>();
        services.TryAddScoped<IEventBus, EventBus.EventBus>();

        builder.Host.UseWolverine(option =>
        {
            option.UseFluentValidation(
                RegistrationBehavior.ExplicitRegistration);

            option.Durability.MessageStorageSchemaName = "wolverine";
            option.MultipleHandlerBehavior = MultipleHandlerBehavior.Separated;
            option.Durability.MessageIdentity = MessageIdentity.IdAndDestination;
            option.ServiceLocationPolicy = ServiceLocationPolicy.AlwaysAllowed;

            option.UseRuntimeCompilation();
            option.UseRabbitMq(conn =>
            {
                conn.HostName = rabbitMqSettings.Host;
                conn.Port = int.Parse(rabbitMqSettings.Port, CultureInfo.InvariantCulture);
                conn.UserName = rabbitMqSettings.UserName;
                conn.Password = rabbitMqSettings.Password;
            })
            .AutoProvision();

            option.ApplyModuleMessagingConfiguration(builder.Services);

        });

        services.AddOpenTelemetry()
                .ConfigureResource(resource => resource.AddService(serviceName))
                .WithTracing(tracing =>
                {
                    tracing
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddEntityFrameworkCoreInstrumentation()
                        .AddRedisInstrumentation()
                        .AddNpgsql()
                        .AddSource(WolverineTracing.ActivitySource.Name);

                    tracing.AddOtlpExporter();
                });

        return services;

    }
}
