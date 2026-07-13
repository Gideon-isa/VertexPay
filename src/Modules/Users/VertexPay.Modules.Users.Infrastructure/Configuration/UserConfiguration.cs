using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Common.Domain;
using VertexPay.Common.Infrastructure.Data;
using VertexPay.Modules.Users.Domain.Users.Entities;

namespace VertexPay.Modules.Users.Infrastructure.Configuration;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {

        builder.ToTable("users");

        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.IdentityId)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(u => u.IdentityId)
            .IsUnique();

        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("email")
                .HasMaxLength(200)
                .IsRequired();

            email.HasIndex(e => e.Value).IsUnique();
        });

        builder.OwnsOne(u => u.PhoneNumber, phone =>
        {
            phone.Property(p => p.Value)
                .HasMaxLength(20);
        });

        builder.OwnsOne(u => u.FullName, fullName =>
        {
            fullName.Property(f => f.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            fullName.Property(f => f.LastName)
                .IsRequired()
                .HasMaxLength(100);

            fullName.Property(f => f.MiddleName)
                .IsRequired()
                .HasMaxLength(100); 
        });

        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.Area)
                .HasMaxLength(200);

            address.Property(a => a.AddressDetails)
                .HasMaxLength(200);

            address.Property(a => a.State)
                .HasMaxLength(100);

            address.Property(a => a.Landmark)
                .HasMaxLength(200);

            address.Property(a => a.PostalCode);

            address.Property(a => a.LGA)
                .HasMaxLength(20);
        });
    }
}
