using System.Reflection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Wallets.Application;
using VertexPay.Modules.Wallets.Presentation;
using Wolverine;
using Wolverine.RabbitMQ;
using static VertexPay.Common.Messages.Topology.MessagingTopology;

namespace VertexPay.Modules.Wallets.Infrastructure.Messaging;

public class WalletModuleMessagingConfiguration : IModuleMessagingConfiguration
{
    public Assembly[] HandlerAssemblies => 
        [ 
            WalletInfrastructureAssemblyReference.InfrastructureAssembly, 
            WalletApplicationAssemblyReference.ApplicationAssembly, 
            WalletPresentaionAssemblyReference.PresentationAssembly
        ];

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public void Configure(WolverineOptions opts)
    {
        //opts.PublishMessage<WalletCreated>()
        //    .ToRabbitExchange(Exchanges.Ledger, configure =>
        //    {
        //        configure.ExchangeType = ExchangeType.Fanout;
        //        configure.BindQueue(Queues.WalletCredited_Transactions);
        //        configure.BindQueue(Queues.WalletCredited_Notifications);
        //    });

        //opts.PublishMessage<VendingLedgerPosted>()
        //    .ToRabbitExchange(Exchanges.Ledger, configure =>
        //    {
        //        configure.ExchangeType = ExchangeType.Fanout;
        //        configure.BindQueue(Queues.VendingLedgerPosted_Transactions);
        //    });


        //opts.PublishMessage<VendingLedgerPostingFailed>()
        //    .ToRabbitExchange(Exchanges.Ledger, exchange =>
        //    {
        //        exchange.ExchangeType = ExchangeType.Fanout;
        //        exchange.BindQueue(Queues.VendingLedgerPostingFailed_Transactions);
        //    });

        // What Wallet LISTENS TO
        opts.ListenToRabbitQueue(Queues.UserRegistered_Wallets);
        //opts.ListenToRabbitQueue(Queues.PaymentConfirmed_Ledger);
        //opts.ListenToRabbitQueue(Queues.RefundRequested_Ledger);
        //opts.ListenToRabbitQueue(Queues.FulfillmentRequested_Vending);

    }
}
