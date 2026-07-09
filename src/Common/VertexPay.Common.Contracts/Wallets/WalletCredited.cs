using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Wallets;

public sealed record WalletCredited(
    Guid WalletId,
    Guid UserId,
    decimal Amount,
    string Currency,
    DateTimeOffset CreditedAt) : IntegrationEvent;
