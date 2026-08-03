using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Presentation.FundWallet;

internal sealed record FundWalletRequest(
    decimal Amount,
    Currency Currency,
    string IdempotencyKeyVale,
    string Provider,
    string CustomerReference,
    string CustomerEmail); 
