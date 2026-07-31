using System.Text.Json.Serialization;

namespace VertexPay.Modules.Payments.Application.Models.Flutterwave;

public sealed class FlutterwaveInitializeRequest
{
    [JsonPropertyName("tx_ref")]
    public string TxRef { get; init; } = "";

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "";

    [JsonPropertyName("redirect_url")]
    public string RedirectUrl { get; init; } = "";

    [JsonPropertyName("customer")]
    public Customer Customer { get; init; } = default!;

    [JsonPropertyName("customizations")]
    public Customizations Customizations { get; init; } = default!;
}

public sealed class Customer
{
    public string Email { get; set; }
    public string Name { get; set; }
}

public sealed class Customizations
{
    public string Title { get; set; }
    public string Description { get; set; }
}
