using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Abstractions;
using NSwag;
using NSwag.Generation.AspNetCore;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace VertexPay.Api.OpenApi.Processors;

internal sealed class SwaggerGlobalAuthProcessor : IOperationProcessor
{
    private readonly string _scheme;

    public SwaggerGlobalAuthProcessor() : this(JwtBearerDefaults.AuthenticationScheme) { }

    public SwaggerGlobalAuthProcessor(string scheme)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scheme);
        _scheme = scheme;
    }

    public bool Process(OperationProcessorContext context)
    {
        var aspNetCoreContext = (AspNetCoreOperationProcessorContext)context;

        IList<object> endpointMetadata = ResolveEndpointMetadata(aspNetCoreContext);
        
        if (endpointMetadata is null)
        { 
            return true;
        }

        if (endpointMetadata.Any(m => m is AllowAnonymousAttribute || m is IAllowAnonymous))
        {
            return true;
        }

        OpenApiOperation operation = context.OperationDescription?.Operation;

        if (operation is null)
        {
            return true;
        }

        operation.Security ??= new List<OpenApiSecurityRequirement>();

        if (operation.Security.Count == 0 )
        {
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                { _scheme, Array.Empty<string>() }
            });
        }
        return true;
    }



    #region Private Methods

    private static IList<object> ResolveEndpointMetadata(AspNetCoreOperationProcessorContext context)
    {
        ActionDescriptor descriptor = context.ApiDescription.ActionDescriptor; 
        if (descriptor.EndpointMetadata is { Count: > 0 } metadata)
        {
            return metadata;
        }
        return descriptor.TryGetPropertyValue<IList<object>>(nameof(ActionDescriptor.EndpointMetadata));
    }
    #endregion

}
