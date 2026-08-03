using Microsoft.EntityFrameworkCore;
using VertexPay.Modules.Ledger.Infrastructure.Database;
using VertexPay.Modules.Payments.Infrastructure.Database;
using VertexPay.Modules.Transactions.Infrastructure.Database;
using VertexPay.Modules.Users.Infrastructure.Database;
using VertexPay.Modules.Wallets.Infrastructure.Database;

namespace VertexPay.Api.Extensions;

internal static class MigrationExtensions
{
    internal static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        ApplyMigration<UsersDbContext>(scope);
        ApplyMigration<WalletDbContext>(scope);
        ApplyMigration<LedgerDbContext>(scope);
        ApplyMigration<PaymentDbContext>(scope);
        ApplyMigration<TransactionDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope) where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();
        context.Database.Migrate();
    }
}
