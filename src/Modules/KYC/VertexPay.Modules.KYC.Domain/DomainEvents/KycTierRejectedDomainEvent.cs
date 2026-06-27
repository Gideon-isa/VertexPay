using VertexPay.Common.Domain;
using VertexPay.Modules.KYC.Domain.Enums;

namespace VertexPay.Modules.KYC.Domain.DomainEvents;

public sealed class KycTierRejectedDomainEvent(Guid RequestId, Guid UserId, KycTier RequestedTier, string Reason) : DomainEvent
{
    public Guid RequestId { get; set; } = RequestId;
    public Guid UserId { get; set; } = UserId;
    public KycTier RequestedTier { get; set; } = RequestedTier;
    public string Reason { get; set; } = Reason;
}
