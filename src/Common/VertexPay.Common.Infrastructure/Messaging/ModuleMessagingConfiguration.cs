using ImTools;
using Microsoft.Extensions.DependencyInjection;
using VertexPay.Common.Application.Messaging;
using Wolverine;

namespace VertexPay.Common.Infrastructure.Messaging;

internal static class ModuleMessagingConfiguration
{
    public static WolverineOptions ApplyModuleMessagingConfiguration(this WolverineOptions opts, IServiceCollection services)
    {
        ServiceProvider tempProvider = services.BuildServiceProvider();
        IEnumerable<IModuleMessagingConfiguration> configurations = tempProvider.GetServices<IModuleMessagingConfiguration>();

        foreach (IModuleMessagingConfiguration config in configurations)
        {
            config.HandlerAssemblies.ForEach(assembly => opts.Discovery.IncludeAssembly(assembly));
            config.Configure(opts);
        }
        return opts;

    }
}
