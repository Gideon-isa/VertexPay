using VertexPay.Modules.Payments.Domain.Entities;

namespace VertexPay.Modules.Payments.Application.Initiate;

public sealed record PaymentInitializationResult(Payment Payment, Uri CheckoutUrl);

