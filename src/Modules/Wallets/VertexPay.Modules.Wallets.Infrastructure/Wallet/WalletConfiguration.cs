using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Infrastructure.Wallet;

internal sealed class WalletConfiguration : IEntityTypeConfiguration<Domain.Entities.Wallet>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Wallet> builder)
    {
        builder.ToTable("wallet");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.CreatedAtUtc)
                .IsRequired();

        builder.Property(w => w.UserId)
                .IsRequired();

        builder.Property(w => w.CreatedAtUtc)
                .IsRequired();

        builder.Property(w => w.Status)
                .HasConversion<string>()
                .IsRequired();
    }
}
