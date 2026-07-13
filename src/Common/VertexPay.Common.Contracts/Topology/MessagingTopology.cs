namespace VertexPay.Common.Messages.Topology;

public static class MessagingTopology
{
    // ── Exchanges ────────────────────────────────────────────────────────────
    // One exchange per publishing module — named after the module, not the message.
    // A module publishes ALL its messages to its own exchange.
    public static class Exchanges
    {
        public const string Users = "vertexpay.users";
        public const string Payments = "vertexpay.payments";
        public const string Wallets = "vertexpay.wallets";
        public const string Transactions = "vertexpay.transactions";
        public const string Ledger = "vertexpay.ledger";
        public const string Fulfillment = "vertexpay.fulfillment";
        public const string Refunds = "vertexpay.refunds";
        public const string Reconciliation = "vertexpay.reconciliation";
        public const string KYC = "vertexpay.kyc";
        public const string Notifications = "vertexpay.notifications";
        public const string Admin = "vertexpay.admin";
    }

    // ── Queues ───────────────────────────────────────────────────────────────
    // Named as: {publishing-module}.{message}.{consuming-module}
    // This makes every queue name self-documenting:
    //   - who published it
    //   - what message it carries
    //   - who consumes it
    public static class Queues
    {
        // UserRegistered → consumed by Wallets
        public const string UserRegistered_Wallets = "users.registered.wallets";

        // UserRegistered → consumed by KYC (future)
        public const string UserRegistered_Kyc = "users.registered.kyc";

        // PaymentConfirmedIntegrationEvent → consumed by Ledger
        public const string PaymentConfirmed_Ledger = "payments.confirmed.ledger";

        // PaymentConfirmedIntegrationEvent → consumed by Transactions
        public const string PaymentConfirmed_Transactions = "payments.confirmed.transactions";

        // PaymentConfirmedIntegrationEvent → consumed by Notifications
        public const string PaymentConfirmed_Notifications = "payments.confirmed.notifications";

        // WalletCredited → consumed by Transactions
        public const string WalletCredited_Transactions = "wallets.credited.transactions";

        // WalletCredited → consumed by Notifications
        public const string WalletCredited_Notifications = "wallets.credited.notifications";

        // FulfillmentRequested → consumed by UtilityVending
        public const string FulfillmentRequested_Vending = "transactions.fulfillment-requested.vending";

        // FulfillmentCompleted → consumed by Transactions
        public const string FulfillmentCompleted_Transactions = "fulfillment.completed.transactions";

        // FulfillmentCompleted → consumed by Notifications
        public const string FulfillmentCompleted_Notifications = "fulfillment.completed.notifications";

        // FulfillmentFailed → consumed by Transactions
        public const string FulfillmentFailed_Transactions = "fulfillment.failed.transactions";

        // FulfillmentFailed → consumed by Reconciliation
        public const string FulfillmentFailed_Reconciliation = "fulfillment.failed.reconciliation";

        // FulfillmentFailed → consumed by Providers
        public const string FulfillmentFailed_Providers = "fulfillment.failed.providers";

        // FulfillmentFailed → consumed by Notifications
        public const string FulfillmentFailed_Notifications = "fulfillment.failed.notifications";

        // RefundRequested → consumed by Ledger
        public const string RefundRequested_Ledger = "refunds.requested.ledger";

        // WalletRefunded → consumed by Transactions
        public const string WalletRefunded_Transactions = "refunds.wallet-refunded.transactions";
        
        // WalletRefunded → consumed by Notifications
        public const string WalletRefunded_Notifications = "refunds.wallet-refunded.notifications";

        // KycTierApproved → consumed by Users
        public const string KycTierApproved_Users = "kyc.tier-approved.users";

        // KycTierApproved → consumed by Notifications
        public const string KycTierApproved_Notifications = "kyc.tier-approved.notifications";

        // ReconciliationCaseDetected → consumed by Notifications
        public const string ReconciliationDetected_Notifications = "reconciliation.detected.notifications";

        // VendingLedgerPosted → consumed by Transactions
        public const string VendingLedgerPosted_Transactions = "ledger.vending-posted.transactions";

        // VendingLedgerPostingFailed → consumed by Transactions
        public const string VendingLedgerPostingFailed_Transactions = "ledger.vending-posting-failed.transactions";
    }
}
