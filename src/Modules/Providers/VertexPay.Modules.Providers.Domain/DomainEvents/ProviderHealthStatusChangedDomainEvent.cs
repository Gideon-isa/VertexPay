using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Providers.Domain.Enums;

namespace VertexPay.Modules.Providers.Domain.DomainEvents;

public sealed class ProviderHealthStatusChangedDomainEvent(Guid ProviderId, UtilityType TypeOfUtility, ProviderHealthStatus OldStatus, ProviderHealthStatus NewStatus) : DomainEvent
{
    public Guid ProviderId { get; set; } = ProviderId;
    public UtilityType TypeofUtility { get; set; } = TypeOfUtility;
    public ProviderHealthStatus OldStatus { get; set; } = OldStatus;
    public ProviderHealthStatus NewStatus { get; set; } = NewStatus;
}
