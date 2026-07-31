using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Payments.Domain.Entities;

namespace VertexPay.Modules.Payments.Infrastructure.Configuration;

internal sealed class PaymentConfiguration : AuditableEntityConfiguration<Payment, Guid>
{
    public override void Configure(EntityTypeBuilder<Payment> builder)
    {
        base.Configure(builder);

        builder.ToTable("payment");

        builder.Property(p => p.Id)
                .IsRequired();

        builder.Property(p => p.TransactionId)
               .IsRequired();

        builder.Property(p => p.Provider)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(p => p.ProviderReference)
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

        builder.Property(p => p.Status)
               .HasConversion<string>()
               .IsRequired();

        builder.Property(p => p.FailureReason);

        builder.Property(p => p.LastWebhookPayloadHash);
    }
}
