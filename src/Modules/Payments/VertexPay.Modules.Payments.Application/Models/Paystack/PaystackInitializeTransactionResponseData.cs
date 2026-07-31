using System.Text.Json.Serialization;

namespace VertexPay.Modules.Payments.Application.Models.Paystack;

public class PaystackInitializeTransactionResponseData
{
    [JsonPropertyName("authorization_url")]
    public string AuthorizationUrl { get; init; } = "";

    [JsonPropertyName("access-code")]
    public string AccessCode { get; init; } = "";

    [JsonPropertyName("reference")]
    public string Reference { get; init; } = "";
}

