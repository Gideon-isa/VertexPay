using VertexPay.Modules.Users.Application.Users.GetUser;

namespace VertexPay.Modules.Users.Application.Abstractions.Queries;

public interface IUserQuery
{
    Task<UserResponse?> GetAsync(Guid id, CancellationToken cancellationToken = default);
}
