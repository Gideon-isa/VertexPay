using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.UtilityVending.Domain.Enums;

namespace VertexPay.Modules.UtilityVending.Domain.DomainEvents;

public sealed class ProviderHealthStatusChangedDomainEvent(Guid ProviderId, UtilityType TypeOfUtility, ProviderHealthStatus OldStatus, ProviderHealthStatus NewStatus) : DomainEvent
{
    public Guid ProviderId { get; set; } = ProviderId;
    public UtilityType TypeOfUtility { get; set; } = TypeOfUtility;
    public ProviderHealthStatus OldStatus { get; set; } = OldStatus;
    public ProviderHealthStatus NewStatus { get; set; } = NewStatus;
}
