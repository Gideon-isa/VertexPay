
namespace VertexPay.Common.Messages.Wallets;

public sealed record WalletCreated(Guid WalletId,
    Guid UserId,
    DateTimeOffset CreatedAt);
