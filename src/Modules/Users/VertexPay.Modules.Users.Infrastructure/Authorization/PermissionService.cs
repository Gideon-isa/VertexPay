using System;
using VertexPay.Common.Application.Authorization;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Modules.Users.Application.Abstractions.Queries;
using VertexPay.Modules.Users.Domain.Repositories;

namespace VertexPay.Modules.Users.Infrastructure.Authorization;

internal sealed class PermissionService(IUserQuery userQuery) : IPermissionService
{
    public async Task<Result<PermissionsResponse>> GetUserPermissionsAsync(string identityId)
    {
        return await userQuery.GetPermissionsResponseAsync(identityId, CancellationToken.None);
    }
}
