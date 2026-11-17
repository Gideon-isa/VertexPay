using System.Reflection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Modules.Payments.Application;
using VertexPay.Modules.Payments.Presentation;
using Wolverine;

namespace VertexPay.Modules.Payments.Infrastructure.Messaging;

public class PaymentModuleMessagingConfiguration : IModuleMessagingConfiguration
{
    public Assembly[] HandlerAssemblies => 
        [ 
            PaymentInfrastructureAssemblyReference.InfrastructureAssembly, 
            PaymentApplicationAssemblyReference.ApplicationAssembly, 
            PaymentPresentationAssemblyReference.PresentationAssembly
        ];

    public void Configure(WolverineOptions opts)
    {

    }
}
