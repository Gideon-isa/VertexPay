namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Flutterwave;

public sealed class FlutterwaveOptions
{
    public const string Section = "Flutterwave";

    public string BaseUrl { get; init; } = "";

    public string SecretKey { get; init; } = "";

    public string SecretHash { get; init; } = "";

    public string RedirectUrl { get; init; } = "";
}
