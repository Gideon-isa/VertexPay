using VertexPay.Common.Domain;

namespace VertexPay.Modules.UtilityVending.Domain.DomainEvents;

public sealed class ProviderDeactivatedDomainEvent(Guid ProviderId) : DomainEvent
{
    public Guid ProviderId { get; set; } = ProviderId;
}
