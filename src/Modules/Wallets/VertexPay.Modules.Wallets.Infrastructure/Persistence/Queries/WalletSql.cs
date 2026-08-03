using VertexPay.Modules.Wallets.Application.GetWallet;
using VertexPay.Modules.Wallets.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Persistence.Queries;

internal static class WalletSql
{
    public const string GetWalletByIdSql =
    $"""
        SELECT 
        id As {nameof(WalletResponse.Id)}, 
        user_id AS {nameof(WalletResponse.UserId)},
        status As {nameof(WalletResponse.Status)}
        FROM {WalletTable.Wallet}
        WHERE id = @Id
        """;


    public const string GetWalletByUserIdSql =
    $"""
        SELECT 
        id As {nameof(WalletResponse.Id)}, 
        user_id AS {nameof(WalletResponse.UserId)},
        status As {nameof(WalletResponse.Status)}
        FROM {WalletTable.Wallet}
        WHERE user_id = @UserId
        """;


    public const string GetWalletsSql =
    $"""
        SELECT 
        id As {nameof(WalletResponse.Id)}, 
        user_id AS {nameof(WalletResponse.UserId)},
        status As {nameof(WalletResponse.Status)}
        FROM {WalletTable.Wallet}
        """;

    public const string GetWalletIdSql =
    $"""
        SELECT 
        id As {nameof(WalletResponse.Id)},
        FROM {WalletTable.Wallet}
        WHERE user_id = @UserId
    """;

}
