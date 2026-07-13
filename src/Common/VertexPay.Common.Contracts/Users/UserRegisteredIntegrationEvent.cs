using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Users;

public sealed record UserRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Email { get; init; }

    public UserRegisteredIntegrationEvent(Guid id, DateTimeOffset occurredAt, Guid userId, string email) : base (id,  occurredAt)
    {
        UserId = userId;
        Email = email;
    }
}


