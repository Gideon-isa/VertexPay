using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Infrastructure.Configuration;

public sealed class CommissionPolicyConfiguration : AuditableEntityConfiguration<CommissionPolicy, Guid>
{
    public override void Configure(EntityTypeBuilder<CommissionPolicy> builder)
    {
        base.Configure(builder);

        builder.ToTable("commission_policy");
        builder.HasKey(c => c.Id);
        builder.Property(x => x.ProviderId);

        builder.Property(x => x.ProductType)
               .HasConversion<string>();

        builder.Property(x => x.CommissionType)
               .HasConversion<string>();

        builder.Property(x => x.RateOrAmount)
               .HasPrecision(18, 4);

        builder.Property(x => x.IsActive);

        builder.Property(x => x.EffectiveFromUtc);

        builder.Property(x => x.DeactivatedAtUtc);

        builder.HasIndex(x => new
        {
            x.ProviderId,
            x.ProductType,
        }).IsUnique();
    }
}
