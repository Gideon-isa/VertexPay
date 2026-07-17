using Microsoft.AspNetCore.Authentication;
using Serilog;
using VertexPay.Api.Constants;
using VertexPay.Api.Extensions;
using VertexPay.Api.Middleware;
using VertexPay.Common.Domain;
using VertexPay.Common.Infrastructure;
using VertexPay.Common.Infrastructure.EventBus;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Ledger.Infrastructure;
using VertexPay.Modules.Users.Infrastructure;
using VertexPay.Modules.Wallets.Infrastructure;
using Wolverine;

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

builder.Services.AddApplication([
    VertexPay.Modules.Users.Application.UserApplicationAssemblyReference.ApplicationAssembly,
    VertexPay.Modules.Ledger.Application.LedgerApplicationAssemblyReference.ApplicationAssembly]);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddWalletModule(builder.Configuration);
builder.Services.AddLedgerModule(builder.Configuration);


builder.Configuration.AddModuleConfiguration([
    Settings.UserSettings, 
    Settings.KycSettings, 
    Settings.PaymentSettings,
    Settings.WalletSettings,
    Settings.LedgerSettings,
    Settings.AdminSettings,
    Settings.NotificationSettings,
    Settings.ProviderSettings,
    Settings.ReconciliationSettings,
    Settings.RefundSettings,
    Settings.TransactionSettings]);

builder.Services.AddCommonInfrastructure(
    builder,
    "test",
    rabbitMqSettings,
    databaseConnectionString, 
    redisConnectionString);

WebApplication app = builder.Build();

IClaimsTransformation resolvedTransform = app.Services.GetRequiredService<IClaimsTransformation>();
Console.WriteLine($"Resolved IClaimsTransformation: {resolvedTransform.GetType().Name}");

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
