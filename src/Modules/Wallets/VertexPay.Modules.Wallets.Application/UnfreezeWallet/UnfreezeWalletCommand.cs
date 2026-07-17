using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Modules.Wallets.Application.UnfreezeWallet;

public sealed record UnfreezeWalletCommand(Guid WalletId, VertexExecutionContext Initiator);
