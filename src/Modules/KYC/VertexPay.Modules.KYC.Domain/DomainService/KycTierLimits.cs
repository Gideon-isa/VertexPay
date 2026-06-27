using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.KYC.Domain.Enums;

namespace VertexPay.Modules.KYC.Domain.DomainService;

/// <summary>
/// The threshold table from PRD §4.12, encoded once. This is declarative policy data —
/// what the caps ARE — not enforcement. Enforcement (checking a single amount against
/// MaxSingleTransaction, and summing today's transactions against MaxDailyCumulative)
/// is the Transactions module's job, since it needs to query transaction history that
/// this lookup has no business knowing about.
///
/// Null means "no cap" — Tier 3 per the PRD. Currency is fixed to NGN here since the
/// PRD's CBN-driven thresholds are explicitly Naira figures; revisit if multi-currency
/// support is ever needed for limits, not just for Money itself.
/// </summary>
public static class KycTierLimits
{
    public static (Money? MaxSingleTransaction, Money? MaxDailyCumulative) For(KycTier tier)
    {
        return tier switch
        {
            KycTier.Tier1 => (Money.Create(50_000m, Currency.Ngn).Value, Money.Create(200_000m, Currency.Ngn).Value),
            KycTier.Tier2 => (Money.Create(200_000m, Currency.Ngn).Value, Money.Create(1_000_000m, Currency.Ngn).Value),
            KycTier.Tier3 => (null, null),
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unmapped KYC tier.")
        };
    }
}
