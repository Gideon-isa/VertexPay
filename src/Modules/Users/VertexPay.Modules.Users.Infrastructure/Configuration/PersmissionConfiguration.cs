using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Modules.Users.Domain.Users.ValueObjects;

namespace VertexPay.Modules.Users.Infrastructure.Configuration;

internal sealed class PersmissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");
        builder.HasKey(p => p.Code);
        builder.Property(p => p.Code).HasMaxLength(100);

        builder.HasData(
            Permission.ApproveKYC,
            Permission.SubmitKyc,
            Permission.ReviewKYCSubmission,
            Permission.UpdateKyc,

            Permission.ReadFundBalance,
            Permission.AutoTriggerRefund,
            Permission.TriggerManualRefund,
            Permission.FundWallet,
            Permission.CreditWallet,
            Permission.DebitWallet,
            Permission.FreezeWallet,
            Permission.UnfreezeWallet,

            Permission.EnableProvider,
            Permission.DisableProvider,
            Permission.ReadProviderHealthStatus,

            Permission.ExecuteFulfillment,

            Permission.MakeTransaction,
            Permission.ReadAllRegistrations,
            Permission.ReadAllTransaction,
            Permission.ReadTransaction,
            Permission.UpdateTransaction,

            Permission.ReadLedger,
            Permission.WriteLedger,

            Permission.ReadOwnNotification,
            Permission.ReadOwnProfile,
            Permission.UpdateOwnProfile,

            Permission.ReadReconciliation,
            Permission.ResolveReconciliation,
            Permission.RunReconciliation
            );
    }
}
