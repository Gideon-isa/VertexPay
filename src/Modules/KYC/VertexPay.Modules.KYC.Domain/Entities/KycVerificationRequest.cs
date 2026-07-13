using System.Diagnostics.SymbolStore;
using VertexPay.Common.Domain;
using VertexPay.Modules.KYC.Domain.DomainEvents;
using VertexPay.Modules.KYC.Domain.Enums;

namespace VertexPay.Modules.KYC.Domain.Entities;

/// <summary>
/// One submission to move a user up exactly one KYC tier (PRD §4.12). DocumentReference
/// points at an already-stored, already-encrypted document — this aggregate never
/// touches the raw file, same opacity pattern as Provider.EncryptedConfig.
///
/// Tier 1 (BVN) is automated — there's no human in that loop, just a real-time
/// verification call (§8: "full BVN integration"). Tier 2/3 require a human reviewer
/// per the admin dashboard's "KYC review and tier upgrade approvals" (§4.13). Approve
/// and Reject both enforce that split: AdminId may be null only for a Tier 1 request.
/// </summary>
public sealed class KycVerificationRequest : AggregateRoot<Guid>
{
    private KycVerificationRequest()
    {
        // EF Core
    }

    private KycVerificationRequest(Guid id, Guid userId, KycTier requestedTier, KycDocumentType documentType, string documentReference, DateTimeOffset submittedAt)
        : base(id)
    {
        UserId = userId;
        RequestedTier = requestedTier;
        DocumentType = documentType;
        DocumentReference = documentReference;
        Status = KycVerificationStatus.Pending;
        SubmittedAt = submittedAt;
    }

    public Guid UserId { get; private set; }

    public KycTier RequestedTier { get; private set; }

    public KycDocumentType DocumentType { get; private set; }

    public string DocumentReference { get; private set; } = null!;

    public KycVerificationStatus Status { get; private set; }

    public DateTimeOffset SubmittedAt { get; private set; }

    public Guid? ReviewedByAdminId { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    public string? RejectionReason { get; private set; }

    /// <summary>
    /// currentTier is supplied by the caller (the same cross-aggregate-data-as-parameter
    /// pattern as Wallet.Close(Money currentBalance)) — this aggregate has no way to
    /// look up the user's tier itself, since that field lives on User in another module.
    /// </summary>
    public static Result<KycVerificationRequest> Create(Guid userId, KycTier currentTier, KycTier requestedTier, KycDocumentType documentType, string documentReference)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<KycVerificationRequest>(new DomainError("400", "Kyc.InvalidUserId, A verification request must be linked to a valid user.", ErrorType.Failure));
        }

        if ((int)requestedTier != (int)currentTier + 1)
        {
            return Result.Failure<KycVerificationRequest>(new DomainError("400", "Kyc.InvalidTierProgression, The requested tier must be exactly one step above the user's current tier.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(documentReference))
        {
            return Result.Failure<KycVerificationRequest>(
                new DomainError("400", "Kyc.DocumentReferenceRequired\", \"A document reference is required to submit a verification request.", ErrorType.Failure));
        }

        var request = new KycVerificationRequest(Guid.NewGuid(), userId, requestedTier, documentType, documentReference, DateTime.UtcNow);

        request.Raise(new KycVerificationRequestDomainEvent(request.Id, userId, requestedTier));

        return request;
    }

    /// <summary>
    /// adminId is required for Tier 2/3 and must be null for Tier 1 — pass null for the
    /// automated BVN path, the actual admin's id otherwise.
    /// </summary>
    public Result Approve(Guid? adminId)
    {
        if (Status != KycVerificationStatus.Pending)
        {
            return Result.Failure(new DomainError("400", "Kyc.AdminIdRequiredForManualTier An admin id is required to review a Tier 2 or Tier 3 verification request.", ErrorType.Failure));
        }

        if (RequestedTier != KycTier.Tier1 && adminId is null)
        {
            return Result.Failure(new DomainError("400", "Kyc.AdminIdRequiredForManualTier An admin id is required to review a Tier 2 or Tier 3 verification request.", ErrorType.Failure));
        }

        Status = KycVerificationStatus.Approved;
        ReviewedByAdminId = adminId;
        ReviewedAt = DateTimeOffset.Now;

        Raise(new KycTierApprovedDomainEvent(Id, UserId, RequestedTier));

        return Result.Success();
    }

    public Result Reject(Guid? adminId, string reason)
    {
        if (Status != KycVerificationStatus.Pending)
        {
            return Result.Failure(new DomainError("400", "Kyc.RejectionReasonRequired, A reason is required to reject a verification request.", ErrorType.Failure));
        }

        if (RequestedTier != KycTier.Tier1 && adminId is null)
        {
            return Result.Failure(new DomainError("400", "Kyc.AdminIdRequiredForManualTier An admin id is required to review a Tier 2 or Tier 3 verification request.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("400", "Kyc.AdminIdRequiredForManualTier An admin id is required to review a Tier 2 or Tier 3 verification request.", ErrorType.Failure));
        }

        Status = KycVerificationStatus.Rejected;
        ReviewedByAdminId = adminId;
        ReviewedAt = DateTimeOffset.UtcNow;
        RejectionReason = reason;

        Raise(new KycTierRejectedDomainEvent(Id, UserId, RequestedTier, reason));

        return Result.Success();
    }
}
