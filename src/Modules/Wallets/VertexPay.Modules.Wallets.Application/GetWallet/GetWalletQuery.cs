using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Modules.Wallets.Application.GetWallet;

public sealed record GetWalletQuery(Guid Id, VertexExecutionContext Context);
