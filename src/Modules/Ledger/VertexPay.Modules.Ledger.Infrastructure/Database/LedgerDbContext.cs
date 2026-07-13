using Microsoft.EntityFrameworkCore;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Modules.Ledger.Application.Abstractions.Data;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Infrastructure.Configuration;

namespace VertexPay.Modules.Ledger.Infrastructure.Database;

public class LedgerDbContext(DbContextOptions<LedgerDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<LedgerTransaction> LedgerTransaction { get; set; }
    public DbSet<CommissionPolicy> CommissionPolicy { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Ledger);

        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new LedgerEntryConfiguration());
        modelBuilder.ApplyConfiguration(new CommissionPolicyConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerTransactionConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
