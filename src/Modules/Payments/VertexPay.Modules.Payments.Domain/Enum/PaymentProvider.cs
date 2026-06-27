namespace VertexPay.Modules.Payments.Domain.Enum;

/// <summary>
/// Payment gateway providers (PRD §4.2/§4.4). Distinct from the generic "Provider"
/// entity in §8, which also covers utility-vending providers — this enum is scoped to
/// the Payment module's own concern: who processed this specific payment.
/// </summary>

public enum PaymentProvider
{
    Paystack = 1,
    Flutterwave = 2
}
