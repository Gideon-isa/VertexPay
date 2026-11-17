using System.Reflection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Common.Messages.Topology;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Ledger.Application;
using VertexPay.Modules.Ledger.Presentation;
using Wolverine;
using Wolverine.RabbitMQ;
using static VertexPay.Common.Messages.Topology.MessagingTopology;

namespace VertexPay.Modules.Ledger.Infrastructure.Messaging;

public class LedgerModuleMessagingConfiguration : IModuleMessagingConfiguration
{
    public Assembly[] HandlerAssemblies => 
        [ 
        LedgerApplicationAssemblyReference.ApplicationAssembly, 
        LedgerPresentaionAssemblyReference.PresentationAssembly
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

        //// What Ledger LISTENS TO
        //opts.ListenToRabbitQueue(Queues.PaymentConfirmed_Ledger);
        //opts.ListenToRabbitQueue(Queues.RefundRequested_Ledger);
        //opts.ListenToRabbitQueue(Queues.FulfillmentRequested_Vending);
    }
}
