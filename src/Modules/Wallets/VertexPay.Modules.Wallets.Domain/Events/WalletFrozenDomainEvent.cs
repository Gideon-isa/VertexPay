using VertexPay.Common.Domain;

namespace VertexPay.Modules.Wallets.Domain.Events;

/// <summary>
/// Raised when a wallet transitions to Frozen for risk control.
/// </summary>
internal sealed class WalletFrozenDomainEvent(Guid UserId, string Reason) : DomainEvent
{
    public Guid UserId { get; init; } = UserId;
    public string Reason { get; init; } = Reason;
}
