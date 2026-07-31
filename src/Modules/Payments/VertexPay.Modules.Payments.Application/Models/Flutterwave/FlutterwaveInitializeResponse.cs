namespace VertexPay.Modules.Payments.Application.Models.Flutterwave;

public sealed class FlutterwaveInitializeResponse
{
    public string Status { get; init; } = "";

    public string Message { get; init; } = "";

    public FlutterwaveTransactionResponse Data { get; init; } = default!;
}
