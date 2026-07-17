using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Modules.Wallets.Application.CloseWallet;

public sealed record CloseWalletCommand(Guid WalletId, string Currency, VertexExecutionContext ExecutionContext);
