using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Enums;

namespace VertexPay.Modules.Ledger.Domain.Entities;

/// <summary>
/// Defines how VertexPay's commission is calculated for a given provider + product
/// combination (PRD §4.2/4.7 — providers are vended at a wholesale discount; this
/// captures that discount as an explicit, auditable policy rather than a hardcoded rate).
/// One active policy exists per (ProviderId, ProductType) pair at any time.
/// </summary>
public sealed class CommissionPolicy : AggregateRoot<Guid>
{
    private CommissionPolicy()
    {
        // EF Core
    }

    private CommissionPolicy(
        Guid id,
        Guid providerId,
        UtilityType productType,
        CommissionType type,
        decimal rateOrAmount,
        DateTimeOffset effectiveFromUtc)
        : base(id)
    {
        ProviderId = providerId;
        ProductType = productType;
        CommissionType = type;
        RateOrAmount = rateOrAmount;
        EffectiveFromUtc = effectiveFromUtc;
        IsActive = true;
    }

    public Guid ProviderId { get; private set; }
    public UtilityType ProductType { get; private set; }   // Airtime, Electricity, CableTV
    public CommissionType CommissionType { get; private set; }              // Percentage or Fixed
    public decimal RateOrAmount { get; private set; }              // e.g. 0.03m (3%) or 20m (₦20 flat)
    public bool IsActive { get; private set; }
    public DateTimeOffset EffectiveFromUtc { get; private set; }
    public DateTimeOffset? DeactivatedAtUtc { get; private set; }

    public static Result<CommissionPolicy> Create(
        Guid providerId,
        UtilityType productType,
        CommissionType type,
        decimal rateOrAmount)
    {
        if (rateOrAmount <= 0)
        {
            return Result.Failure<CommissionPolicy>(new DomainError("400", "The Rate must be positive", ErrorType.Failure));
        }

        if (type == Enums.CommissionType.Percentage && rateOrAmount >= 1)
        {
            return Result.Failure<CommissionPolicy>(new DomainError("400", "Percentage Must  BeFractional", ErrorType.Failure));
        }

       return new CommissionPolicy(
            Guid.NewGuid(), providerId, productType, type, rateOrAmount, DateTime.UtcNow);
    }

    /// <summary>
    /// The actual calculation. Returns the commission VertexPay keeps and the net
    /// amount owed to the provider — these always sum back to <paramref name="grossAmount"/>.
    /// </summary>
    public CommissionCalculation Calculate(decimal grossAmount)
    {
        decimal commission = CommissionType switch
        {
            Enums.CommissionType.Percentage => Math.Round(grossAmount * RateOrAmount, 2, MidpointRounding.ToEven),
            Enums.CommissionType.Fixed => RateOrAmount,
            _ => throw new InvalidOperationException("Unknown commission type.")
        };

        // Fixed fees can't exceed the transaction itself — guard against misconfigured policies
        commission = Math.Min(commission, grossAmount);

        decimal providerPayable = grossAmount - commission;

        return new CommissionCalculation(grossAmount, commission, providerPayable);
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(new DomainError("400", "already inactive", ErrorType.Failure));
        }

        IsActive = false;
        DeactivatedAtUtc = DateTime.UtcNow;
        return Result.Success();
    }
}
