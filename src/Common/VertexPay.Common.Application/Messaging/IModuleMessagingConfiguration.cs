using System.Reflection;
using Wolverine;

namespace VertexPay.Common.Application.Messaging;

public interface IModuleMessagingConfiguration
{
    Assembly[] HandlerAssemblies { get; }   
    void Configure(WolverineOptions opts);
}
