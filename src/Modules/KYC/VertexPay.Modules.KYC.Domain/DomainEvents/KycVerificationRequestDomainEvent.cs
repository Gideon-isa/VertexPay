using VertexPay.Common.Domain;
using VertexPay.Modules.KYC.Domain.Enums;

namespace VertexPay.Modules.KYC.Domain.DomainEvents;

public sealed class KycVerificationRequestDomainEvent(Guid RequestId, Guid UserId, KycTier RequestedTier) : DomainEvent
{
    public Guid RequestId { get; set; } = RequestId;
    public Guid UserId { get; set; } = UserId;
    public KycTier RequestedTier { get; set; } = RequestedTier;
}
