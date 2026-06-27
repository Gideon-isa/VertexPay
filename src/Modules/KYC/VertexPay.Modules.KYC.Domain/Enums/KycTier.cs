namespace VertexPay.Modules.KYC.Domain.Enums;

/// <summary>
/// Owned conceptually by the Users module (kycTier lives on User per PRD §6), but
/// referenced by Transactions to enforce per-tier transaction caps (§4.12) — that
/// read happens on every transaction, not just KYC ones, which is what puts this in
/// the shared kernel rather than the KYC module itself.
/// </summary>
public enum KycTier
{
    Tier1 = 1,
    Tier2 = 2,
    Tier3 = 3
}
