using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Application.Exceptions;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Users;
using VertexPay.Modules.Users.Application.Users.GetUser;
using VertexPay.Modules.Users.Domain;
using VertexPay.Modules.Users.Domain.Users.DomainEvents;
using VertexPay.Modules.Users.Domain.Users.Entities;
using Wolverine;

namespace VertexPay.Modules.Users.Application.Users.RegisterUser;

internal sealed class UserRegisteredDomainEventHandler(IMessageBus messageBus, IEventBus eventBus) : DomainEventHandler<UserRegisteredDomainEvent>
{
    public override async Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancelToken = default)
    {
        Result<UserResponse> result = await messageBus.InvokeAsync<UserResponse>(new GetUserQuery(domainEvent.UserId), cancelToken);

        if (result.IsFailure)
        {
            throw new VertexPayException(nameof(GetUserQuery), result.Error);
        }

        UserResponse user = result.Value;

        await eventBus.PublishAsync(new UserRegisterdIntegrationEvent(
            domainEvent.Id, 
            domainEvent.OccurredAtUtc, 
            user.Id, 
            user.Email, 
            user.RegisteredAt), cancelToken);
    }
}
