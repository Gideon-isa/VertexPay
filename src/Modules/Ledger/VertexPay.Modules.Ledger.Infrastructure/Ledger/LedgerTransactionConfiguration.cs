using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Infrastructure.Ledger;

public sealed class LedgerTransactionConfiguration : IEntityTypeConfiguration<LedgerTransaction>
{
    public void Configure(EntityTypeBuilder<LedgerTransaction> builder)
    {
        builder.ToTable("ledger_transactions");
        builder.HasKey(l => l.Id);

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
