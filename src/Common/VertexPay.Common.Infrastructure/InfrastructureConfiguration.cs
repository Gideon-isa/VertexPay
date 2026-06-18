using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Quartz;
using StackExchange.Redis;
using VertexPay.Common.Application.Caching;
using VertexPay.Common.Application.Data;
using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Infrastructure.Authentication;
using VertexPay.Common.Infrastructure.Authorization;
using VertexPay.Common.Infrastructure.Caching;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Common.Infrastructure.EventBus;
using Wolverine;
using Wolverine.RabbitMQ;
using Wolverine.Runtime;

namespace VertexPay.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,  
        string serviceName,
        string databaseConnectionString,
        string redisConnectionString)
    {
        services.AddAuthenticationInternal();
        services.AddAuthorizationInternal();

        NpgsqlDataSource npgsqlDataSource = new NpgsqlDataSourceBuilder(databaseConnectionString).Build();
        services.TryAddSingleton(npgsqlDataSource);

        services.TryAddScoped<IDbConnectionFactory, DbConnectionFactory>();
        //services.TryAddSingleton<InsertOutboxMessagesInterceptor>();

        services.AddQuartz();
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

        //hostBuilder.UseWolverine(option =>
        //{
        //    option.Discovery.IncludeAssembly(typeof(RegisterUserHandler).Assembly);
        //    option.Durability.MessageStorageSchemaName = "wolverine";
        //    option.MultipleHandlerBehavior = MultipleHandlerBehavior.Separated;
        //    option.Durability.MessageIdentity = MessageIdentity.IdAndDestination;

        //    option.UseRuntimeCompilation();
        //    option.UseRabbitMq(conn =>      
        //    {
        //        conn.HostName = rabbitMqSettings.Host;
        //        conn.Port = int.Parse(rabbitMqSettings.Port, CultureInfo.InvariantCulture);
        //        conn.UserName = rabbitMqSettings.UserName;
        //        conn.Password = rabbitMqSettings.Password;
        //    });
        //});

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
