using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Common.Application.Authorization;

public sealed record PermissionsResponse(Guid UserId, string UserRole ,HashSet<string> Permissions);

