using VertexPay.Common.Domain;

namespace VertexPay.Modules.Wallets.Domain.Events;

/// <summary>
/// Raised when a wallet is permanently closed. By the time this fires, the zero-balance
/// invariant has already been enforced by Wallet.Close().
/// </summary>
internal sealed class WalletClosedDomainEvent(Guid WalletId) : DomainEvent
{
    public Guid WalletId { get; set; } = WalletId;
}
