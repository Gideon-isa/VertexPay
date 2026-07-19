using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Application.CloseWallet;

public sealed record CloseWalletCommand(
    Guid WalletId, 
    ClosureReasonType ReasonType, 
    string? Description, 
    Currency Currency, 
    VertexExecutionContext ExecutionContext);

