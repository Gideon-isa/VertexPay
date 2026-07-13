using VertexPay.Common.Application.Execution;

namespace VertexPay.Modules.Wallets.Application.UnfreezeWallet;

public sealed record UnfreezeWalletCommand(Guid WalletId, VertexExecutionContext Initiator);
