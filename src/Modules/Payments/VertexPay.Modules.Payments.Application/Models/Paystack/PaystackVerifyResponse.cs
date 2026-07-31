namespace VertexPay.Modules.Payments.Application.Models.Paystack;

public sealed class PaystackVerifyResponse
{
    public bool Status { get; init; }
    public string Message { get; init; } = "";
    public VerifyTransactionResponseData Data { get; init; } = default!;
}

