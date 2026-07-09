using Microsoft.Extensions.DependencyInjection;
using VertexPay.Common.Domain.Messaging;
using Wolverine;

namespace VertexPay.Common.Infrastructure.Messaging;

internal static class ModuleMessagingConfiguration
{
    public static WolverineOptions ApplyModuleMessagingConfiguration(this WolverineOptions opts, IServiceCollection services)
    {
        ServiceProvider tempProvider = services.BuildServiceProvider();
        IEnumerable<IModuleMessagingConfiguration> configurations = tempProvider.GetServices<IModuleMessagingConfiguration>();

        foreach (IModuleMessagingConfiguration config in  configurations)
        {
            opts.Discovery.IncludeAssembly(config.HandlerAssembly);
            config.Configure(opts);
        }
        return opts;
    }
}
