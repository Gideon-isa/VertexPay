namespace VertexPay.Modules.KYC.Domain.Enums;

/// <summary>
/// What kind of evidence a verification request carries (PRD §4.12). Phone isn't
/// listed — it's verified during signup (OTP) per §4.1, before KYC tiers are even
/// relevant, so it never shows up as a KYC document type here.
/// </summary>
public enum KycDocumentType
{
    Bvn = 1,
    GovernmentId = 2,
    ProofOfAddress = 3
}
