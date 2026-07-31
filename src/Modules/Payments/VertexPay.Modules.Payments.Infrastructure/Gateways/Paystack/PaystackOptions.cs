namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Paystack;

internal sealed class PaystackOptions
{
    public const string Section = "Paystack";
    public string BaseUrl { get; init; } = "";

    public string SecretKey { get; init; } = "";

    public string CallbackUrl { get; init; } = "";

    public string WebhookSecret { get; init; } = "";
}
