using System.Text.Json.Serialization;

namespace VertexPay.Modules.Users.Infrastructure.Identity;

internal sealed class AuthToken
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; }

}
