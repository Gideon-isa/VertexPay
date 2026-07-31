namespace VertexPay.Modules.Payments.Application.Abstractions;

public sealed class VerifyPaymentResult
{
    public bool IsSuccessful { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public string ProviderReference { get; init; }
    public DateTimeOffset? PaidAt { get; init; }
    public DateTimeOffset? CreatedAt { get; init; }
    public string Channel { get; init; }
    
}
    
