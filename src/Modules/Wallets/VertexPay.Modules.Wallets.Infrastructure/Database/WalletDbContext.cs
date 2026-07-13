using Microsoft.EntityFrameworkCore;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Modules.Ledger.Infrastructure.Database;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Infrastructure.Configuration;

namespace VertexPay.Modules.Wallets.Infrastructure.Database;

public class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Domain.Entities.Wallet> Wallet { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Wallet);

        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new WalletConfiguration());


        base.OnModelCreating(modelBuilder);
    }
}
