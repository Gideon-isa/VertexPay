using VertexPay.Common.Application.Authorization;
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

    public const string GetPermissionsResponseSql =
        $"""
        SELECT 
            u.id,
          
            ur.role_name,
            rp.permission_code
        FROM
            users.users As u
            INNER JOIN users.user_roles AS ur ON ur.user_id = u.id
            INNER JOIN users.role_permissions AS rp ON rp.role_name = ur.role_name
        WHERE
            u.identity_id = @IdentityId
        """;
}
