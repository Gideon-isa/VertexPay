namespace VertexPay.Modules.Payments.Application.Models;

public sealed record GatewaySessionResult(string ProviderReference, Uri CheckoutUrl);
