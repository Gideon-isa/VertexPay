using VertexPay.Common.Application.Execution;

namespace VertexPay.Modules.Wallets.Application.CloseWallet;

public sealed record CloseWalletCommand(Guid WalletId, string Currency, VertexExecutionContext ExecutionContext);
