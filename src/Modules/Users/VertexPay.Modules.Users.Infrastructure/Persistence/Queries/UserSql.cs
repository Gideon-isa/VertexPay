using VertexPay.Modules.Users.Application.Users.GetUser;
using VertexPay.Modules.Users.Infrastructure.Database;

namespace VertexPay.Modules.Users.Infrastructure.Persistence.Queries;

internal static class UserSql
{
    public const string GetUserSql =
        $"""
        SELECT 
        id As {nameof(UserResponse.Id)}, 
        email AS {nameof(UserResponse.Email)}
        FROM {UserTable.Users}
        WHERE id = @Id
        """;
}
