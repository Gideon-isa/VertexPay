using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Application.FundWallet;

public sealed record FundWalletCommand(
    VertexExecutionContext VertexExecutionContext,
    decimal Amount, 
    Currency Currency, 
    string IdempotencyKeyValue, 
    string Provider, 
    string CustomerReference, 
    string CustomerEmail);

