using System.Globalization;
using JasperFx.CodeGeneration.Model;
using Microsoft.Extensions.Options;
using Serilog;
using VertexPay.Api.Extensions;
using VertexPay.Api.Middleware;
using VertexPay.Common.Application;
using VertexPay.Common.Infrastructure;
using VertexPay.Common.Infrastructure.EventBus;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Users.Application.Users.RegisterUser;
using VertexPay.Modules.Users.Infrastructure;
using Wolverine;
using Wolverine.FluentValidation;
using Wolverine.RabbitMQ;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig
    .ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


builder.Services.AddOpenApiDocumentation(builder.Configuration);

string databaseConnectionString = builder.Configuration.GetConnectionString("Database")!;
string redisConnectionString = builder.Configuration.GetConnectionString("Cache")!;

RabbitMqSettings rabbitMqSettings = builder
    .Configuration
    .GetSection(nameof(RabbitMqSettings))
    .Get<RabbitMqSettings>()!;

builder.Host.UseWolverine(option =>
{
    option.UseFluentValidation(
        RegistrationBehavior.ExplicitRegistration);

    option.Discovery.IncludeAssembly(typeof(RegisterUserHandler).Assembly);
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
    });
});

builder.Services.AddApplication([
    VertexPay.Modules.Users.Application.AssemblyReference.Assembly,]);


builder.Services.AddInfrastructure(
    "test", 
    databaseConnectionString, 
    redisConnectionString);

builder.Configuration.AddModuleConfiguration(["users", "kyc", "payments", "ledger", "admin", "notifications", "providers", "reconciliation", "refunds", "transaction"]);

builder.Services.AddUsersModule(builder.Configuration);

WebApplication app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApiDocumentation();
    app.ApplyMigrations();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapEndpoints();

await app.RunAsync();
