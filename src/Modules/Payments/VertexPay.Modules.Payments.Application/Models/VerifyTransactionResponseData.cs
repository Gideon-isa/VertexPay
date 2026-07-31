using System.Text.Json.Serialization;

namespace VertexPay.Modules.Payments.Application.Models;

public class VerifyTransactionResponseData
{
    public long Id { get; init; }
    public string Status { get; init; } = "";
    public string Reference { get; init; } = "";
    public int Amount { get; init; }
    public string Currency { get; init; } = "";
    [JsonPropertyName("paid_at")]
    public DateTimeOffset PaidAt { get; init; }
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
    public string Channel { get; init; } = "";
}
