namespace VertexPay.Modules.Transactions.Infrastructure.Database;

internal static class Schemas
{
    internal const string Transaction = "transactions";
}

internal static class TransactionTable
{
    internal const string Transaction = $"{Schemas.Transaction}.transactions";
}
