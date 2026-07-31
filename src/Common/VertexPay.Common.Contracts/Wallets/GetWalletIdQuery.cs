namespace VertexPay.Common.Messages.Wallets;

public sealed record GetWalletIdQuery(Guid UserId, CancellationToken CancellationToken = default);
