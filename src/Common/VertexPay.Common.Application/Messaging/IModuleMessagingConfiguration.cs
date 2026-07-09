using System.Reflection;
using Wolverine;

namespace VertexPay.Common.Domain.Messaging;

public interface IModuleMessagingConfiguration
{
    Assembly HandlerAssembly { get; }   
    void Configure(WolverineOptions opts);
}
