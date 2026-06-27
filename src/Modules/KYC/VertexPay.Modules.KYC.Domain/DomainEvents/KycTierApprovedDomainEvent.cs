using VertexPay.Common.Domain;
using VertexPay.Modules.KYC.Domain.Enums;

namespace VertexPay.Modules.KYC.Domain.DomainEvents;

/// <summary>
/// The Users module subscribes to this and is what actually updates User.KycTier — this
/// module only decides whether the evidence justifies the upgrade, it never reaches
/// into another module's aggregate to change it directly.
/// </summary>
public sealed class KycTierApprovedDomainEvent(Guid RequestId, Guid UserId, KycTier ApprovedTier) : DomainEvent
{
    public Guid RequestId { get; set; } = RequestId;
    public Guid UserId { get; set; } = UserId;
    public KycTier ApprovedTier { get; set; } = ApprovedTier;
}
