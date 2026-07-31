namespace VertexPay.Modules.Payments.Infrastructure.Database;

internal static class Schemas
{
    internal const string Payment = "payment";
}

internal static class PaymentTable
{
    internal const string Payment = $"{Schemas.Payment}.payment";
}
