using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Ledger.Domain.Errors;

public static class CommissionPolicyError
{
    public static DomainError NoActiveCommissionPolicy(Guid ProviderId, string utilityType) => new DomainError("400", $"No active commision policy for provider id {ProviderId} for type {utilityType}", ErrorType.NotFound);

    public static DomainError InvalidUtilityType(Guid ProviderId, string utilityType) => new DomainError("400", $"No active commision policy for provider id {ProviderId} for type {utilityType}", ErrorType.NotFound);
}
