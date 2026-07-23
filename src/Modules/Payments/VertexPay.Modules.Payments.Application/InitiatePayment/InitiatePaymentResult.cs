using VertexPay.Modules.Payments.Domain.Entities;

namespace VertexPay.Modules.Payments.Application.InitiatePayment;

public sealed record InitiatePaymentResult(Guid Payment, Uri CheckoutUrl);
public sealed record PaymentInitializationResult(Payment Payment, Uri CheckoutUrl);

