using System;
using System.Collections.Generic;
using System.Text;
using VertexPay.Common.Application.Authorization;
using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Infrastructure.Authorization;

internal sealed class PermissionService : IPermissionService
{
    public Task<Result<PermissionsResponse>> GetUserPermissionsAsync(string identityId)
    {
        throw new NotImplementedException();
    }
}
