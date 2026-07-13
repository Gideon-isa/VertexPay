using VertexPay.Common.Domain;
using VertexPay.Modules.Users.Application.Abstractions.Queries;

namespace VertexPay.Modules.Users.Application.Users.GetUser;

public sealed class GetUserHandler
{
    private readonly IUserQuery _userQuery;

    public GetUserHandler(IUserQuery userQuery)
    {
        _userQuery = userQuery;
    }

    public async Task<Result<UserResponse>> Handle(GetUserQuery query, CancellationToken cancelToken)
    {
        Result<UserResponse> user = await _userQuery.GetAsync(query.UserId, cancelToken);
        if (user is null)
        {
            return Result.Failure<UserResponse>(new DomainError("400", "user not found", ErrorType.Failure));
        }
        return user;
    }
}
