using Microsoft.EntityFrameworkCore;
using VertexPay.Modules.Ledger.Application.Abstractions.Data;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Infrastructure.Ledger;

namespace VertexPay.Modules.Ledger.Infrastructure.Database;

public class LedgerDbContext(DbContextOptions<LedgerDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<LedgerTransaction> LedgerTransaction { get; set; }
    public DbSet<CommissionPolicy> CommissionPolicy { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Ledger);
        modelBuilder.ApplyConfiguration<LedgerEntry>(new LedgerEntryConfiguration());
        modelBuilder.ApplyConfiguration<CommissionPolicy>(new CommissionPolicyConfiguration());
        modelBuilder.ApplyConfiguration<LedgerTransaction>(new LedgerTransactionConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
