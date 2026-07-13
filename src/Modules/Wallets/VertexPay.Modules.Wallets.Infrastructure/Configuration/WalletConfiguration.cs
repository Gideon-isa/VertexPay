using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Infrastructure.Configuration;

internal sealed class WalletConfiguration : AuditableEntityConfiguration<Wallet, Guid>
{
    public override void Configure(EntityTypeBuilder<Wallet> builder)
    {
        base.Configure(builder);

        builder.ToTable("wallet");

        builder.Property(w => w.UserId)
                .IsRequired();

        builder.Property(w => w.Status)
                .HasConversion<string>()
                .IsRequired();
    }
}
