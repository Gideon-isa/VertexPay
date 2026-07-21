using VertexPay.Common.Domain.Authorization;
using VertexPay.Modules.Wallets.Domain.Entities;
using Wolverine.ErrorHandling;


namespace VertexPay.Modules.Wallets.Application.FreezeWallet;

public sealed record FreezeWalletCommand(Guid WalletId, FreezeReasonType ReasonType, string ReasonDetails, VertexExecutionContext Initaitor);
