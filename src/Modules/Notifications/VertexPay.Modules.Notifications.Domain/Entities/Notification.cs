using VertexPay.Common.Domain;
using VertexPay.Modules.Notifications.Domain.Enums;

namespace VertexPay.Modules.Notifications.Domain.Entities;

public sealed class Notification : AggregateRoot<Guid>
{
    private Notification()
    {
        // EF Core
    }

    private Notification(Guid id, Guid? userId, NotificationChannel channel, NotificationEvent notificationEvent, string message, DateTimeOffset createdAtUtc)
        : base(id)
    {
        UserId = userId;
        Channel = channel;
        Event = notificationEvent;
        Message = message;
        Status = NotificationStatus.Pending;
        CreatedAtUtc = createdAtUtc;
    }

    /// <summary>
    /// Null for Admin/Engineering-audience notifications (e.g. ReconciliationAlert) —
    /// those don't target a specific end user. See NotificationAudience.
    /// </summary>
    public Guid? UserId { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public NotificationEvent Event { get; private set; }

    public string Message { get; private set; } = null!;

    public NotificationStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? SentAtUtc { get; private set; }

    public static Result<Notification> Create(Guid? userId, NotificationChannel channel, NotificationEvent notificationEvent, string message, NotificationAudience audience)
    {
        if (audience == NotificationAudience.User && userId is null)
        {
            return Result.Failure<Notification>(new DomainError("400", "Notification.UserIdRequiredForUserAudience A user id is required for a User-audience notification.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            return Result.Failure<Notification>(new DomainError("400", "Notification.MessageRequired, Notification message content is required.", ErrorType.Failure));
        }

        return new Notification(Guid.NewGuid(), userId, channel, notificationEvent, message, DateTimeOffset.Now);
    }

    public Result MarkSent()
    {
        if (Status != NotificationStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Notification.InvalidTransition, Cannot transition a notification from '{Status}' to '{NotificationStatus.Sent}'.", ErrorType.Failure));
        }

        Status = NotificationStatus.Sent;
        SentAtUtc = DateTimeOffset.Now;

        return Result.Success();
    }

    public Result MarkFailed(string reason)
    {
        if (Status != NotificationStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Notification.InvalidTransition, Cannot transition a notification from '{Status}' to '{NotificationStatus.Failed}'.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("400", "Notification.FailureReasonRequired\", \"A reason is required to mark a notification as failed.", ErrorType.Failure));
        }

        Status = NotificationStatus.Failed;
        FailureReason = reason;

        return Result.Success();
    }
}
