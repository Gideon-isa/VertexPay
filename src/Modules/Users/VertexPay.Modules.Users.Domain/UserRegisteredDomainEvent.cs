using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Domain;

public sealed class UserRegisteredDomainEvent(Guid userId) : DomainEvent
{
    public Guid UserId { get; init; } = userId;
}
