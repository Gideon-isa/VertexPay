using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Transactions.Domain.Entities;

namespace VertexPay.Modules.Transactions.Infrastructure.Configuration;

internal sealed class TransactionConfiguration : AuditableEntityConfiguration<Transaction, Guid>
{
    public override void Configure(EntityTypeBuilder<Transaction> builder)
    {
        base.Configure(builder);

        builder.ToTable("transactions");

        builder.Property(p => p.Id)
                .IsRequired();

        builder.Property(p => p.UserId)
               .IsRequired();

        builder.Property(p => p.Type)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(p => p.Status)
                .HasConversion<string>()
               .IsRequired();

        builder.OwnsOne(l => l.Amount, ownBuilder =>
        {
            ownBuilder.Property(a => a.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 2)
            .IsRequired();

            ownBuilder.Property(a => a.Currency)
            .HasColumnName("currency")
            .HasConversion<string>()
            .HasMaxLength(3)
            .IsRequired();
        });

        builder.OwnsOne(l => l.IdempotencyKey, ownBuilder =>
        {
            ownBuilder.Property(a => a.Value)
            .HasColumnName("value")
            .IsRequired();
        });

        builder.Property(p => p.CreatedAtUtc);

        builder.Property(p => p.UpdatedAtUtc);

        builder.Property(p => p.FailureReason);
    }
}
