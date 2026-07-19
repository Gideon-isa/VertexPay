using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain;
using VertexPay.Common.Infrastructure.Authentication;
using VertexPay.Common.Application.Exceptions;
using VertexPay.Common.Application.Authorization;
using VertexPay.Common.Domain.Caching;

namespace VertexPay.Common.Infrastructure.Authorization;

internal sealed class CustomClaimsTransformation(
    IServiceScopeFactory serviceScopeFactory,
    ICacheService cacheService) : IClaimsTransformation
{
    private static string CacheKey(string identityId) => $"user-permissions:{identityId}";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.HasClaim(c => c.Type == CustomClaims.Sub))
        {
            return principal;
        }

        string identityId = principal.GetIdentityId();
        PermissionsResponse permissionsResponse = await GetCachedOrFetchedPermissionAsync(identityId);

        var claimsIdentity = new ClaimsIdentity();
        claimsIdentity.AddClaim(new Claim(CustomClaims.Sub, permissionsResponse.UserId.ToString()));
        claimsIdentity.AddClaim(new Claim(CustomClaims.Role, permissionsResponse.UserRole!));

        foreach (string permission in permissionsResponse.Permissions)
        {
            claimsIdentity.AddClaim(new Claim(CustomClaims.Permission, permission));
        }

        principal.AddIdentity(claimsIdentity);
        return principal;
    }


    #region
    private async Task<PermissionsResponse> GetCachedOrFetchedPermissionAsync(string identityId)
    {
        string cacheKey = CacheKey(identityId);
        PermissionsResponse permissionResponse = await cacheService.GetAsync<PermissionsResponse>(cacheKey);
        if (permissionResponse is not null)
        {
            return permissionResponse;
        }

        using IServiceScope scope = serviceScopeFactory.CreateScope();
        IPermissionService permissionService = scope.ServiceProvider.GetRequiredService<IPermissionService>();

        Result<PermissionsResponse> result = await permissionService.GetUserPermissionsAsync(identityId);

        if (result.IsFailure || result?.Value is null)
        {
            throw new VertexPayException(nameof(IPermissionService.GetUserPermissionsAsync), result?.Error);
        }

        await cacheService.SetAsync(cacheKey, result.Value, expiration: TimeSpan.FromMinutes(30), CancellationToken.None);

        return result.Value;
    }
    #endregion
}
