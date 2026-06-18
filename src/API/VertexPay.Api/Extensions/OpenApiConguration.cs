using System.Reflection;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NJsonSchema.Generation;
using NSwag.Generation.AspNetCore;
using NSwag.Generation.Processors.Security;
using RabbitMQ.Client;
using VertexPay.Api.OpenApi.Options;
using VertexPay.Api.OpenApi.Processors;

namespace VertexPay.Api.Extensions;

internal static class OpenApiConguration
{
    internal static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services, IConfiguration config)
    {
        SwaggerSettings swaggerSettings = config.GetSection(nameof(SwaggerSettings)).Get<SwaggerSettings>()!;
        services.AddEndpointsApiExplorer();

        // Versioning
        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ReportApiVersions = true;
        });

        services.AddOpenApiDocument(document =>
        {
            document.DocumentName = "v1";

            document.SchemaSettings.UseXmlDocumentation = true;
            document.SchemaSettings.SchemaNameGenerator =
                new CustomSchemaNameGenerator();

            ConfigureDocument(document, swaggerSettings);

        });

        return services;

    }

    public static IApplicationBuilder UseOpenApiDocumentation(
        this IApplicationBuilder app)
    {
        app.UseOpenApi();

        app.UseSwaggerUi(options =>
        {
            options.DocumentTitle = "VertexPay API";

            options.DefaultModelsExpandDepth = -1;
            options.DocExpansion = "none";
            options.TagsSorter = "alpha";
        });

        return app;
    }


    #region Private Methods
    private static void ConfigureDocument(AspNetCoreOpenApiDocumentGeneratorSettings document, SwaggerSettings swaggerSettings)
    {
        document.PostProcess = doc =>
        {
            doc.Info.Title = swaggerSettings?.Title;
            doc.Info.Description = swaggerSettings?.Description;
            doc.Info.Contact = new NSwag.OpenApiContact
            {
                Name = swaggerSettings?.ContactName,
                Email = swaggerSettings?.ContactEmail,
                Url = swaggerSettings?.ContactUrl,
            };
            doc.Info.License = new NSwag.OpenApiLicense
            {
                Name = swaggerSettings?.LicenseName,
                Url = swaggerSettings?.LicenseUrl,
            };
        };
        document.AddSecurity(JwtBearerDefaults.AuthenticationScheme, new NSwag.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "Enter your Bearer token to attach it as a header on you request",
            In = NSwag.OpenApiSecurityApiKeyLocation.Header,
            Type = NSwag.OpenApiSecuritySchemeType.Http,
            Scheme = JwtBearerDefaults.AuthenticationScheme,
            BearerFormat = "JWT"
        });

        string xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        _ = Path.Combine(AppContext.BaseDirectory, xmlFile);

        document.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor());
        document.OperationProcessors.Add(new SwaggerGlobalAuthProcessor());
        document.OperationProcessors.Add(new SwaggerHeaderAttributeProcessor());
    }

    #endregion


    internal sealed class CustomSchemaNameGenerator : ISchemaNameGenerator
    {
        public string Generate(Type type)
        {
            return type.FullName?.Replace("+", ".") ?? type.Name;
        }
    }
}
