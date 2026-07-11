
namespace VertexPay.Common.Messages.Wallets;

public sealed record WalletClosed(Guid WalletId, DateTimeOffset CreatedAt);
