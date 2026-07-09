using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace VertexPay.Common.Domain;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddApplication(this IServiceCollection services, Assembly[] moduleAssemblies)
    {

        services.AddValidatorsFromAssemblies(moduleAssemblies, includeInternalTypes: true);
        return services;
    }
}
