using VertexPay.Common.Domain;

namespace VertexPay.Modules.Wallets.Domain.Events;

/// <summary>
/// Raised when a wallet is created (typically right after UserRegistered, per PRD §4.2
/// "Auto-created on user signup"). The Ledger/notification modules can subscribe to this
/// independently — Wallet does not need to know who cares.
/// </summary>
internal sealed class WalletCreatedDomainEvent(Guid walletId, Guid userId) : DomainEvent
{
    public Guid WalletId { get; init; } = walletId;
    public Guid UserId { get; init; } = userId;
}
