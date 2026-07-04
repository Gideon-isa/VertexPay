using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Domain.Repositories;

public interface ICommissionPolicyRepository
{
    Task<CommissionPolicy?> GetActiveAsync(Guid providerId, UtilityType productType, CancellationToken ct = default);
    Task AddAsync(CommissionPolicy policy, CancellationToken ct = default);
}
