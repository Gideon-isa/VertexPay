namespace VertexPay.Modules.Ledger.Application.PostWalletFunding;

public sealed record PostWalletFundingCommand(
    Guid BusinessTransactionId,
    Guid WalletId,
    decimal Amount,
    string Currency);

