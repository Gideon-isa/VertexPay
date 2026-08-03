using System.Data.Common;
using Dapper;
using VertexPay.Common.Application.Data;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;
using VertexPay.Modules.Wallets.Application.GetWallet;
using VertexPay.Modules.Wallets.Domain.Enum;

namespace VertexPay.Modules.Wallets.Infrastructure.Persistence.Queries;

public sealed class WalletQuery(IDbConnectionFactory dbConnectionFactory) : IWalletQuery
{
    public async Task<WalletResponse?> GetByIdAsync(Guid walletId)
    {
        await using DbConnection connection =  await dbConnectionFactory.OpenConnectionAsync();
        string sql = WalletSql.GetWalletByIdSql;
        return await connection.QueryFirstOrDefaultAsync<WalletResponse>(sql, new { Id = walletId });
    }

    public async Task<WalletResponse?> GetByUserIdAsync(Guid userId)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        string sql = WalletSql.GetWalletByUserIdSql;
        return await connection.QueryFirstOrDefaultAsync<WalletResponse>(sql, new { UserId = userId });
    }

    public async Task<Guid> GetWalletIdAsync(Guid userId)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        string sql = WalletSql.GetWalletIdSql;
        return await connection.QueryFirstOrDefaultAsync<Guid>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<WalletResponse>> GetWalletsAsync()
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
        string sql = WalletSql.GetWalletsSql;
        return (await connection.QueryAsync<WalletEntity>(sql))
            .Select(w => new WalletResponse(w.Id.ToString(), w.UserId.ToString(), w.Status.ToString()));
    }

    public sealed record class WalletEntity(Guid Id, Guid UserId, WalletStatus Status);
}
