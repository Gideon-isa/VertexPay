using VertexPay.Common.Domain;

namespace VertexPay.Modules.Providers.Domain.DomainEvents;

public sealed class ProviderActivatedDomainEvent(Guid ProviderId) : DomainEvent
{
    public Guid ProviderId { get; set; } = ProviderId;
}
