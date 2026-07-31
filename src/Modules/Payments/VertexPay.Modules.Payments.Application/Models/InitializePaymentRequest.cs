namespace VertexPay.Modules.Payments.Application.Models;

public sealed class InitializePaymentRequest
{
    public Guid PaymentId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public string Email { get; init; }
    public string CustomerName { get; init; }
    public string Reference { get; init; }  
    public Uri CallbackUrl { get; init; }

    public InitializePaymentRequest()
    {
        
    }
}

