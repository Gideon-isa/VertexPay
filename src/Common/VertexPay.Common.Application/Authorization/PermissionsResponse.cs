namespace VertexPay.Common.Domain.Authorization;

public sealed record PermissionsResponse(Guid UserId, HashSet<string> Permissions);

