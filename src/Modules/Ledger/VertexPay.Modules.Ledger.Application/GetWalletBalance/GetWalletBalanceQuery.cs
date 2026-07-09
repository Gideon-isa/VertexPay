namespace VertexPay.Modules.Ledger.Application.GetWalletBalance;

public sealed record GetWalletBalanceQuery(Guid WalletId, string Currency);
