using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Infrastructure.Configuration;

public sealed class LedgerTransactionConfiguration : AuditableEntityConfiguration<LedgerTransaction, Guid>
{
    public override void Configure(EntityTypeBuilder<LedgerTransaction> builder)
    {
        base.Configure(builder);

        builder.ToTable("ledger_transactions");

        builder.HasMany<LedgerEntry>(l => l.Entries)
               .WithOne()
               .HasForeignKey(l => l.LedgerTransactionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(l => l.Entries)
                .HasField("_entries")
               .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(l => l.BusinessTransactionId)
               .IsRequired();

        builder.HasIndex(l => l.BusinessTransactionId);

        builder.HasIndex(l => l.CreatedAtUtc);

        builder.HasIndex(l => l.ReversesLedgerTransactionId);

    }
}
