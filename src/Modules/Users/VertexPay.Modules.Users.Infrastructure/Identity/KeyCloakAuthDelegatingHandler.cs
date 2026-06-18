using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace VertexPay.Modules.Users.Infrastructure.Identity;

internal sealed partial class KeyCloakAuthDelegatingHandler(IOptions<KeyCloakOptions> options) : DelegatingHandler
{
    private readonly KeyCloakOptions _options = options.Value;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        AuthToken authorizationToken = await GetAuthorizationToken(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authorizationToken.AccessToken);
        HttpResponseMessage httpResponseMessage = await base.SendAsync(request, cancellationToken);
        httpResponseMessage.EnsureSuccessStatusCode();
        return httpResponseMessage;
    }

    #region Private Method
    private async Task<AuthToken> GetAuthorizationToken(CancellationToken cancellation)
    {
        var authRequestParameters = new KeyValuePair<string, string>[]
        {
            new("client_id", _options.ConfidentialClientId),
            new("client_secret", _options.ConfidentialClientSecret),
            new("scope", "openid"),
            new("grant_type", "client_credentials")
        };

        Console.WriteLine($"TokenUrl: {_options.TokenUrl}");
        Console.WriteLine($"ClientId: {_options.ConfidentialClientId}");
        Console.WriteLine($"Secret Length: {_options.ConfidentialClientSecret?.Length}");


        using var authRequestContent = new FormUrlEncodedContent(authRequestParameters);
        using var authRequest = new HttpRequestMessage(HttpMethod.Post, new Uri(_options.TokenUrl));
        authRequest.Content = authRequestContent;
        using HttpResponseMessage authorizationResponse = await base.SendAsync(authRequest,cancellation);
        string body = await authorizationResponse.Content.ReadAsStringAsync(cancellation);
        if (!authorizationResponse.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Keycloak failed. Status: {authorizationResponse.StatusCode}, Body: {body}");
        }
        authorizationResponse.EnsureSuccessStatusCode();
        return await authorizationResponse.Content.ReadFromJsonAsync<AuthToken>(cancellation);
    }
    #endregion
}
