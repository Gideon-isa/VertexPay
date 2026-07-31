namespace VertexPay.Modules.Payments.Application.ReversePayment;

public sealed record ReversePaymentCommand(string ProviderReference, string WebhookPayloadHash);
