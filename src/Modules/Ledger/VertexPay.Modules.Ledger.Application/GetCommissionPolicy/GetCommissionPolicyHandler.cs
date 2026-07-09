using System.Security.Cryptography;
using JasperFx.CodeGeneration.Frames;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;

namespace VertexPay.Modules.Ledger.Application.GetCommissionPolicy;

public sealed class GetCommissionPolicyHandler
{
    private readonly ICommissionPolicyRepository _commissionPolicyRepository;

    public GetCommissionPolicyHandler(ICommissionPolicyRepository commissionPolicyRepository)
    {
        _commissionPolicyRepository = commissionPolicyRepository;
    }

    public async Task<Result<CommissionPolicy>> Handle(GetCommissionPolicyQuery query, CancellationToken cancellationToken)
    {

        if (!Enum.TryParse(query.UtilityType, ignoreCase: true, out UtilityType utilityType))
        {
            return Result.Failure<CommissionPolicy>(CommissionPolicyError.InvalidUtilityType(query.ProviderId, query.UtilityType));
        }

        CommissionPolicy? policy = await _commissionPolicyRepository.GetActiveAsync(query.ProviderId, utilityType, cancellationToken);

        if (policy is null) 
        {
            return Result.Failure<CommissionPolicy>(CommissionPolicyError.NoActiveCommissionPolicy(query.ProviderId, query.UtilityType));
        }

        return Result.Success(policy);
    }
}
