using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Data;
using VertexPay.Modules.Users.Application.Abstractions.Queries;
using VertexPay.Modules.Users.Application.Users.GetUser;

namespace VertexPay.Modules.Users.Infrastructure.Persistence.Queries;

public sealed class UserQuery : IUserQuery
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public UserQuery(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }
    public async Task<UserResponse?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await _dbConnectionFactory.OpenConnectionAsync();
        string sql = UserSql.GetUserSql;
        UserResponse user = await connection.QuerySingleOrDefaultAsync<UserResponse>(
            sql,
            new
            {
                Id = id
            });

        return user;
    }
}
