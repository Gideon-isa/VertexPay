using VertexPay.Common.Application.Authorization;
using VertexPay.Common.Domain;

namespace VertexPay.Common.Domain.Authorization;

public interface IPermissionService
{
    Task<Result<PermissionsResponse>> GetUserPermissionsAsync(string identityId);
}
