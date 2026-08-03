using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Serilog;
using VertexPay.Api.Constants;
using VertexPay.Api.Extensions;
using VertexPay.Api.Middleware;
using VertexPay.Common.Application;
using VertexPay.Common.Infrastructure;
using VertexPay.Common.Infrastructure.EventBus;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Ledger.Infrastructure;
using VertexPay.Modules.Payments.Infrastructure;
using VertexPay.Modules.Transactions.Infrastructure;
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

builder.Services.ConfigureHttpJsonOptions(option =>
{
    option.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApiDocumentation(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("SwaggerUi", policy =>
        policy.WithOrigins("http://localhost:5003")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

string databaseConnectionString = builder.Configuration.GetConnectionString("Database")!;
string redisConnectionString = builder.Configuration.GetConnectionString("Cache")!;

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

RabbitMqSettings rabbitMqSettings = builder
    .Configuration
    .GetSection(nameof(RabbitMqSettings))
    .Get<RabbitMqSettings>()!;

builder.Services.AddApplication([
    VertexPay.Modules.Users.Application.UserApplicationAssemblyReference.ApplicationAssembly,
    VertexPay.Modules.Ledger.Application.LedgerApplicationAssemblyReference.ApplicationAssembly,
    VertexPay.Modules.Payments.Application.PaymentApplicationAssemblyReference.ApplicationAssembly,
    VertexPay.Modules.Transactions.Application.TransactionApplicationAssemblyReference.ApplicationAssembly]);

builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddWalletModule(builder.Configuration);
builder.Services.AddLedgerModule(builder.Configuration);
builder.Services.AddPaymentModule(builder.Configuration);
builder.Services.AddTransactionModule(builder.Configuration);


builder.Services.AddCommonInfrastructure(
    builder,
    "test",
    rabbitMqSettings,
    databaseConnectionString, 
    redisConnectionString);

WebApplication app = builder.Build();

app.UseExceptionHandler();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApiDocumentation();
    app.ApplyMigrations();
}

app.UseHttpsRedirection();

app.UseCors("SwaggerUi");

app.UseAuthentication();

app.UseAuthorization();

app.MapEndpoints();

await app.RunAsync();
