namespace VertexPay.Modules.Payments.Domain.Abstractions;

public sealed record GatewaySessionResult(string ProviderReference, Uri CheckoutUrl);
