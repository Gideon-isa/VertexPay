namespace VertexPay.Common.Messages.Payments;

public sealed record InitiatePaymentResult(Guid Payment, Uri CheckoutUrl);

