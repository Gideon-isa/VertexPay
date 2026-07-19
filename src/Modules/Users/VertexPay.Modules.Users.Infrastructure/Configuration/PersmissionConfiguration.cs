using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Domain.Authorization;

namespace VertexPay.Modules.Users.Infrastructure.Configuration;

internal sealed class PersmissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");
        builder.HasKey(p => p.Code);
        builder.Property(p => p.Code)
               .HasMaxLength(100);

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
            Permission.CloseWallet,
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
            Permission.RunReconciliation);


    builder.HasMany<Role>()
                .WithMany()
                .UsingEntity(joinBuilder =>
                {
                    joinBuilder.ToTable("role_permissions");

                    joinBuilder.HasData(
                        //Member permissions
                        CreateRolePermissiom(Role.Member, Permission.FundWallet),
                        CreateRolePermissiom(Role.Member, Permission.CloseWallet),
                        CreateRolePermissiom(Role.Member, Permission.ReadFundBalance),
                        CreateRolePermissiom(Role.Member, Permission.MakeTransaction),
                        CreateRolePermissiom(Role.Member, Permission.ReadTransaction),
                        CreateRolePermissiom(Role.Member, Permission.ReadOwnProfile),
                        CreateRolePermissiom(Role.Member, Permission.UpdateOwnProfile),
                        CreateRolePermissiom(Role.Member, Permission.UpdateKyc),
                        CreateRolePermissiom(Role.Member, Permission.SubmitKyc),
                        CreateRolePermissiom(Role.Member, Permission.ReadOwnNotification),

                        // Admin
                        CreateRolePermissiom(Role.Administrator, Permission.ReadAllRegistrations),
                        CreateRolePermissiom(Role.Administrator, Permission.ReadAllTransaction),
                        CreateRolePermissiom(Role.Administrator, Permission.ReadLedger),
                        CreateRolePermissiom(Role.Administrator, Permission.ReadReconciliation),
                        CreateRolePermissiom(Role.Administrator, Permission.TriggerManualRefund),
                        CreateRolePermissiom(Role.Administrator, Permission.DisableProvider),
                        CreateRolePermissiom(Role.Administrator, Permission.EnableProvider),
                        CreateRolePermissiom(Role.Administrator, Permission.ReviewKYCSubmission),
                        CreateRolePermissiom(Role.Administrator, Permission.ApproveKYC),
                        CreateRolePermissiom(Role.Administrator, Permission.FreezeWallet),
                        CreateRolePermissiom(Role.Administrator, Permission.UnfreezeWallet)); 
                });
    }


    private static object CreateRolePermissiom(Role role, Permission permission)
    {
        return new
        {
            RoleName = role.Name,
            PermissionCode = permission.Code,
        };
    }
}
