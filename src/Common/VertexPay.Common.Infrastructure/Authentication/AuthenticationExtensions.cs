using Microsoft.Extensions.DependencyInjection;

namespace VertexPay.Common.Infrastructure.Authentication;

internal static class AuthenticationExtensions
{
    internal static IServiceCollection AddAuthenticationInternal(this IServiceCollection services)
    {
        services.AddAuthorization();
        services.AddAuthentication().AddBearerToken();
        services.AddHttpContextAccessor();
        services.ConfigureOptions<JwtBearerConfigureOption>();
                
        return services;
    }
}
