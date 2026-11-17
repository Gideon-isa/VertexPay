using System.Reflection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Modules.Transactions.Application;
using VertexPay.Modules.Transactions.Presentation;
using Wolverine;

namespace VertexPay.Modules.Transactions.Infrastructure.Messaging;

public class TransactionModuleMessagingConfiguration : IModuleMessagingConfiguration
{
    public Assembly[] HandlerAssemblies => 
        [ 
            TransactionInfrastructureAssemblyReference.InfrastructureAssembly, 
            TransactionApplicationAssemblyReference.ApplicationAssembly, 
            TransactionPresentationAssemblyReference.PresentationAssembly
        ];

    public void Configure(WolverineOptions opts)
    {

    }
}
