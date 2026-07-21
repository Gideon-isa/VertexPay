using System.Security.Claims;
using ImTools;
using Microsoft.IdentityModel.JsonWebTokens;
using VertexPay.Common.Application.Exceptions;

namespace VertexPay.Common.Infrastructure.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirst(CustomClaims.Sub)?.Value;
        return Guid.TryParse(userId, out Guid parsedUserId) ?
            parsedUserId : throw new VertexPayException("User identifier is unavailable");
    }

    public static string GetIdentityId(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
            throw new VertexPayException("User identity is unavailable");
    }

    public static HashSet<string> GetPermissions(this ClaimsPrincipal? principal) 
    {
        IEnumerable<Claim> permissionClaims = principal?.FindAll(CustomClaims.Permission) ??
            throw new VertexPayException("Permissions are unavailable");

        return permissionClaims.Select(c => c.Value).ToHashSet();
    }

    public static string GetUserName(this ClaimsPrincipal? principal)
    {
        return principal?.Claims.First(c => c.Value == JwtRegisteredClaimNames.Name)?.Value ??
        throw new VertexPayException("Permissions are unavailable");
    }

    public static string GetUserRole(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirst(CustomClaims.Role)?.Value
            ?? throw new Exception("Role claim not found in principal");
    }
}
