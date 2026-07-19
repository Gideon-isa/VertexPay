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
        string userId = principal.FindFirst(CustomClaims.Sub)?.Value 
            ?? throw new Exception("Sub claim not found in principal");

        string role = principal.FindFirst(CustomClaims.Role)?.Value 
            ?? throw new Exception("Role claim not found in principal");

        return role == Role.Administrator.Name
            ? new AdminContext(userId)
            : new UserContext(userId);
    }
}
