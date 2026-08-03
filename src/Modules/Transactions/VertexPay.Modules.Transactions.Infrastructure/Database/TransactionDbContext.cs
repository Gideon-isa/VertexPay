using Microsoft.EntityFrameworkCore;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Modules.Transactions.Application.Abstractions.Data;
using VertexPay.Modules.Transactions.Domain.Entities;
using VertexPay.Modules.Transactions.Infrastructure.Configuration;

namespace VertexPay.Modules.Transactions.Infrastructure.Database;

public class TransactionDbContext(DbContextOptions<TransactionDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Transaction> Transaction { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Transaction);

        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new TransactionConfiguration());
    }
}
