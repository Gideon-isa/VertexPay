namespace VertexPay.Common.Messages.Ledger;

public sealed record GetWalletBalanceResponse(decimal Amount, string Currency);
