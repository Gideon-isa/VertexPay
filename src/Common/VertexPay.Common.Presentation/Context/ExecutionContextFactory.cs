using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Infrastructure.Authentication;
using VertexPay.Common.Infrastructure.Authorization;

namespace VertexPay.Common.Presentation.Context;

public static class ExecutionContextFactory
{
    public static Result<VertexExecutionContext> BuildExecutionContext(ClaimsPrincipal principal)
    {
        Guid userId = principal.GetUserId();
        string role = principal.GetUserRole();
        string userName = principal.GetUserName();

        return role == Role.Administrator.Name
            ? new AdminContext(userId, userName)
            : new UserContext(userId, userName);
    }
}
