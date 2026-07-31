namespace VertexPay.Modules.Payments.Application.Models.Paystack;

public sealed class PaystackInitilalizeResponse
{
    public bool Status { get; init; }
    public string Message { get; init; } = "";
    public PaystackInitializeTransactionResponseData Data { get; init; } = default!;
}

