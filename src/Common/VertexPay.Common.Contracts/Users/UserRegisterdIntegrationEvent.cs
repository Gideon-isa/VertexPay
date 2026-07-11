using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Users;

public sealed record UserRegisterdIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Email { get; init; }
    public DateTimeOffset RegisteredAtUtc { get; init; }

    public UserRegisterdIntegrationEvent(Guid id, DateTimeOffset occurredAtUtc, Guid userId, string email, DateTimeOffset registeredAtUtc) : base (id,  occurredAtUtc)
    {
        UserId = userId;
        Email = email;
        RegisteredAtUtc = registeredAtUtc; 
    }
}


