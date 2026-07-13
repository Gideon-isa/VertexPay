using VertexPay.Common.Application.Execution;
using Wolverine.ErrorHandling;


namespace VertexPay.Modules.Wallets.Application.FreezeWallet;

public sealed record FreezeWalletCommand(Guid WalletId, string Reason, VertexExecutionContext Initaitor);
