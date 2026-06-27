using VertexPay.Common.Domain;

namespace VertexPay.Modules.Wallets.Domain.Events;

/// <summary>
/// Raised when a previously frozen wallet is returned to Active.
/// </summary>
internal sealed class WalletUnfrozenDomainEvent(Guid WalletId) : DomainEvent
{
    public Guid WalletId { get; set; } = WalletId;
}
