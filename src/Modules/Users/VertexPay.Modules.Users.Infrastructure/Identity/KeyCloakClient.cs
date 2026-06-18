using System.Net.Http.Json;
using VertexPay.Modules.Users.Infrastructure.Identity;

namespace VertexPay.Modules.Users.Infrastructure.Identity;

public sealed class KeyCloakClient(HttpClient httpClient) 
{
    internal async Task<string> RegisterUserAsync(UserRepresentation user, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage httpResponseMessage = await httpClient.PostAsJsonAsync("users", user, cancellationToken);
        httpResponseMessage.EnsureSuccessStatusCode();
        return ExtractIdentityIdFromLocationHeader(httpResponseMessage);
    }

    private static string ExtractIdentityIdFromLocationHeader(HttpResponseMessage httpRequestMessage)
    {
        const string usersSegmentName = "users/";
        string? locationHeader = httpRequestMessage.Headers.Location?.PathAndQuery;
        if (locationHeader is null)
        {
            throw new InvalidOperationException("Location header is null");
        }

        int userSegmentValueIndex = locationHeader.IndexOf(usersSegmentName, StringComparison.InvariantCultureIgnoreCase);

        string identityId = locationHeader.Substring(userSegmentValueIndex + usersSegmentName.Length);
        return identityId;
    }


}
