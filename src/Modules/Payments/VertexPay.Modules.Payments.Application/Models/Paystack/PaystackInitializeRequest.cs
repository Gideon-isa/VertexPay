namespace VertexPay.Modules.Payments.Application.Models.Paystack;

public class PaystackInitializeRequest
{
    public string Email { get; init; } = "";
    public long Amount { get; init; }
    public string Reference { get; init; } = "";
    public string CallbackUrl { get; init; } = "";
    public string Currency { get; init; } = "NGN";
}

