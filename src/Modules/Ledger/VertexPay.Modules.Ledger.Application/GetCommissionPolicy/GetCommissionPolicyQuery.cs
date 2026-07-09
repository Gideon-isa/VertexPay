using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Ledger.Application.GetCommissionPolicy;

public sealed record GetCommissionPolicyQuery(Guid ProviderId, string UtilityType);
