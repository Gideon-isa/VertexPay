using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.UtilityVending.Domain.DomainEvents;
using VertexPay.Modules.UtilityVending.Domain.Enums;

namespace VertexPay.Modules.UtilityVending.Domain.Entities;

/// <summary>
/// Scoped to utility providers (MTN, EKEDC, DSTV, etc. — PRD §4.7/§8). Payment gateway
/// providers (Paystack/Flutterwave) deliberately use their own simple enum inside the
/// Payments module instead of this aggregate — Payments has exactly one or two providers
/// at MVP with no per-provider health tracking or admin enable/disable need, so a full
/// aggregate there would be unused ceremony. This module exists because utility
/// providers genuinely need dynamic config, health tracking, and admin on/off control.
///
/// IsActive and HealthStatus are deliberately separate: IsActive is an explicit admin
/// decision; HealthStatus reflects automatic monitoring. A Healthy provider can still be
/// manually disabled, and a Down provider should never be used even if no admin has
/// touched the IsActive switch yet — see IsAvailableForUse.
/// </summary>
public class Provider : AggregateRoot<Guid>
{
    private Provider()
    {
        // EF Core
    }

    private Provider(Guid id, string name, UtilityType type, string encryptedConfig, DateTime createdAtUtc)
        : base(id)
    {
        Name = name;
        Type = type;
        EncryptedConfig = encryptedConfig;
        IsActive = true;
        HealthStatus = ProviderHealthStatus.Healthy;
        UpdatedAtUtc = createdAtUtc;
    }

    public string Name { get; private set; } = null!;

    public UtilityType Type { get; private set; }

    public bool IsActive { get; private set; }

    public ProviderHealthStatus HealthStatus { get; private set; }

    /// <summary>
    /// Already-encrypted at the point it reaches the domain (AES-256 per PRD §7) — this
    /// type never sees or handles plaintext secrets, and never will.
    /// </summary>
    public string EncryptedConfig { get; private set; } = null!;

    public DateTime UpdatedAtUtc { get; private set; }

    public bool IsAvailableForUse => IsActive && HealthStatus != ProviderHealthStatus.Down;

    public static Result<Provider> Create(string name, UtilityType type, string encryptedConfig)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Provider>(new DomainError("400", "Provider.NameRequired, A provider must have a name.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(encryptedConfig))
        {
            return Result.Failure<Provider>(new DomainError("400", "Provider.EncryptedConfigRequired Provider configuration must be supplied already encrypted.", ErrorType.Failure));
        }

        return new Provider(Guid.NewGuid(), name, type, encryptedConfig, DateTime.UtcNow);
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(new DomainError("400", "Provider.AlreadyActive, The provider is already active.", ErrorType.Failure));
        }

        IsActive = true;
        Touch();
        Raise(new ProviderActivatedDomainEvent(Id));

        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(new DomainError("400", "Provider.AlreadyActive The provider is already active.", ErrorType.Failure));
        }

        IsActive = false;
        Touch();
        Raise(new ProviderDeactivatedDomainEvent(Id));

        return Result.Success();
    }

    public Result UpdateConfig(string encryptedConfig)
    {
        if (string.IsNullOrWhiteSpace(encryptedConfig))
        {
            return Result.Failure(new DomainError("400", "Provider configuration must be supplied already encrypted.", ErrorType.Failure));
        }

        EncryptedConfig = encryptedConfig;
        Touch();

        return Result.Success();
    }

    /// <summary>
    /// Called by the health-check job/adapter after each provider call (or a dedicated
    /// ping). No-ops (and raises nothing) if the status hasn't actually changed.
    /// </summary>
    public void RecordHealthStatus(ProviderHealthStatus status)
    {
        if (status == HealthStatus)
        {
            return;
        }

        ProviderHealthStatus previous = HealthStatus;
        HealthStatus = status;
        Touch();

        Raise(new ProviderHealthStatusChangedDomainEvent(Id, Type, previous, status));
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;
}
