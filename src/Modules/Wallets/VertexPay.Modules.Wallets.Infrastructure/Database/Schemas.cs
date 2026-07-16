namespace VertexPay.Modules.Wallets.Infrastructure.Database;

internal static class Schemas
{
    internal const string Wallet = "wallet";
}

internal static class WalletTable
{
    internal const string Wallet = $"{Schemas.Wallet}.wallet";
}
