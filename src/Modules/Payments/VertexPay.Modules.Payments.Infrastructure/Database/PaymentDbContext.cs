using Microsoft.EntityFrameworkCore;
using VertexPay.Common.Infrastructure.Inbox;
using VertexPay.Common.Infrastructure.Outbox;
using VertexPay.Modules.Payments.Application.Abstractions.Data;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Infrastructure.Configuration;

namespace VertexPay.Modules.Payments.Infrastructure.Database;

public class PaymentDbContext(DbContextOptions<PaymentDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Payment> Payment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Payment);

        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());

        modelBuilder.ApplyConfiguration(new PaymentConfiguration());
    }
}
