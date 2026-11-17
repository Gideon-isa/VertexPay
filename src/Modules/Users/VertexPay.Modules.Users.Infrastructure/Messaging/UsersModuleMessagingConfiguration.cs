using System.Reflection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Messages.Topology;
using VertexPay.Common.Messages.Users;
using VertexPay.Modules.Users.Application;
using VertexPay.Modules.Users.Application.Users.RegisterUser;
using VertexPay.Modules.Users.Presentation;
using Wolverine;
using Wolverine.Configuration;
using Wolverine.RabbitMQ;

namespace VertexPay.Modules.Users.Infrastructure.Messaging;

public sealed class UsersModuleMessagingConfiguration : IModuleMessagingConfiguration
{
    public Assembly[] HandlerAssemblies =>  [UserApplicationAssemblyReference.ApplicationAssembly, UserPresentationAssemblyReference.PresentationAssembly];

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public void Configure(WolverineOptions opts)
    {
        // This says:
        // 1. Create a fanout exchange called "users.exchange"
        // 2. Create a queue called "users.registered.wallets"
        // 3. BIND that queue to "users.exchange"
        // 4. Create a queue called "users.registered.kyc"
        // 5. BIND that queue to "users.exchange"
        //
        // When UserRegistered is published to "users.exchange", RabbitMQ fans it out
        // to BOTH queues simultaneously — each module gets its own independent copy.

        PublishingExpression publishing = opts.PublishMessage<UserRegisteredIntegrationEvent>();

        publishing
            .ToRabbitExchange(MessagingTopology.Exchanges.Users, configure =>
            {
                // every bound queue gets a copy
                configure.ExchangeType = ExchangeType.Fanout;

                // THIS is the binding — connecting the exchange to each subscriber's queue
                configure.BindQueue(MessagingTopology.Queues.UserRegistered_Wallets);
            });

        // What User LISTENS TO
        //opts.ListenToRabbitQueue(MessagingTopology.Queues.KycTierApproved_Users);
    }
}
