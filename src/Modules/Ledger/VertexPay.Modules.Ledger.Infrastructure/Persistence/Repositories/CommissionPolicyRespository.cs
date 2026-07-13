using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Repositories;

namespace VertexPay.Modules.Ledger.Infrastructure.Persistence.Repositories;

internal sealed class CommissionPolicyRespository : ICommissionPolicyRepository
{
    public Task AddAsync(CommissionPolicy policy, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<CommissionPolicy?> GetActiveAsync(Guid providerId, UtilityType productType, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
