using System.Net;
using VertexPay.Common.Domain;
using VertexPay.Modules.Users.Application.Abstractions.Identity;
using Microsoft.Extensions.Logging;

namespace VertexPay.Modules.Users.Infrastructure.Identity;

public sealed class IdentityProviderService(
    KeyCloakClient keyCloakClient, 
    ILogger<IdentityProviderService> logger) 
    : IIdentityProviderService
{
    private const string PasswordCredentialType = "Password";
    public async Task<Result<string>> RegisterUserAsync(UserModel userModel, CancellationToken cancellationToken = default)
    {
        var userRepresentation = new UserRepresentation(
            userModel.Email,
            userModel.Email,
            userModel.FirstName,
            userModel.LastName,
            true,
            true,
            [new CredentialRepresentation(PasswordCredentialType, userModel.Password, false)]);

        try
        {
            string identityId = await keyCloakClient.RegisterUserAsync(userRepresentation, cancellationToken);
            return identityId;

        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.Conflict)
        {
            logger.LogError(exception, "User registration failed");
            return Result.Failure<string>(IdentityProviderErrors.EmailIsNotUnique);
        }  
    }
}
