namespace VertexPay.Common.Domain.Authorization;

public sealed class Permission
{
    public static readonly Permission FundWallet = new("wallet:fund");
    public static readonly Permission CloseWallet = new("wallet:close");
    public static readonly Permission ReadFundBalance = new("wallet:read-balance");
    public static readonly Permission MakeTransaction = new("transaction:create");
    public static readonly Permission ReadTransaction = new("transaction:read-own-transaction");
    public static readonly Permission ReadOwnProfile = new("profile:read");
    public static readonly Permission UpdateOwnProfile = new("profile:update");
    public static readonly Permission UpdateKyc = new("kyc:update");
    public static readonly Permission SubmitKyc = new("kyc:submit");
    public static readonly Permission ReadOwnNotification = new("notification:read-own");

    // Admin
    public static readonly Permission ReadAllRegistrations = new("user:read-all");
    public static readonly Permission ReadAllTransaction = new("transaction:read-all");
    public static readonly Permission ReadLedger = new("ledger:read-all");
    public static readonly Permission ReadReconciliation = new("reconciliation:read");
    public static readonly Permission ResolveReconciliation = new("reconciliation:resolve");
    public static readonly Permission TriggerManualRefund = new("refund:initiate");
    public static readonly Permission ReadProviderHealthStatus = new("provider:read");
    public static readonly Permission DisableProvider = new("provider:disable");
    public static readonly Permission EnableProvider = new("provider:enable");
    public static readonly Permission ReviewKYCSubmission = new("kyc:review");
    public static readonly Permission ApproveKYC = new("kyc:approve-tier");
    public static readonly Permission FreezeWallet = new("wallet:freeze");
    public static readonly Permission UnfreezeWallet = new("wallet:unfreeze");

    // System
    public static readonly Permission WriteLedger = new("ledger:write");
    public static readonly Permission UpdateTransaction = new("transaction:update-status");
    public static readonly Permission CreditWallet = new("transaction:credit");
    public static readonly Permission DebitWallet = new("transaction:debit");
    public static readonly Permission ExecuteFulfillment = new("fulfillment:execute");
    public static readonly Permission RunReconciliation = new("reconciliation:run");
    public static readonly Permission AutoTriggerRefund = new("refund:auto-trigger");




    private Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }

}
