

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Infrastructure.Ledger;

public sealed class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.ToTable("ledger_entries");
        builder.HasKey(l => l.Id);
        builder.OwnsOne(l => l.Account, ownBuilder =>
        {
            ownBuilder.Property(a => a.Type)
            .HasColumnName("account_type")
            .HasConversion<string>()
            .IsRequired();

            ownBuilder.Property(a => a.ReferenceId)
            .HasColumnName("account_reference_id");
        });

        builder.OwnsOne(l => l.Amount, ownBuilder =>
        {
            ownBuilder.Property(a => a.Amount)
            .HasColumnName("amount")
            .HasPrecision(18,2)
            .IsRequired();

            ownBuilder.Property(a => a.Currency)
            .HasColumnName("currency")
            .HasConversion<string>()
            .HasMaxLength(3)
            .IsRequired();
        });

        builder.Property(l => l.Type)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.LedgerTransactionId)
               .IsRequired();

        builder.HasIndex(x => x.LedgerTransactionId);

        builder.HasIndex(x => x.CreatedAtUtc);

        builder.HasIndex(x => new
        {
            x.LedgerTransactionId,
            x.Type
        });

    }
}
