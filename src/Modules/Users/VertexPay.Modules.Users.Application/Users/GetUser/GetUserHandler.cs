using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Caching;
using VertexPay.Modules.Users.Application.Abstractions.Queries;

namespace VertexPay.Modules.Users.Application.Users.GetUser;

public sealed class GetUserHandler
{
    private readonly IUserQuery _userQuery;
    private readonly ICacheService _cacheService;

    public GetUserHandler(IUserQuery userQuery, ICacheService cacheService)
    {
        _userQuery = userQuery;
        _cacheService = cacheService;
    }

    public async Task<Result<UserResponse>> Handle(GetUserQuery query, CancellationToken cancelToken)
    {
        UserResponse? cacheUser = await _cacheService.GetAsync<UserResponse>(query.UserId.ToString(), cancelToken);

        if (cacheUser is not null)
        {
            return Result.Success(cacheUser);
        }

        UserResponse user = await _userQuery.GetAsync(query.UserId, cancelToken);
        if (user is null)
        {
            return Result.Failure<UserResponse>(DomainError.NotFound("400", "user not found"));
        }
        await _cacheService.SetAsync(query.UserId.ToString(), user, TimeSpan.FromMinutes(5), cancelToken);

        return Result.Success(user);
    }
}
