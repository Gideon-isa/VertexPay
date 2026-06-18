using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexPay.Modules.Users.Domain.Users.Entities;

namespace VertexPay.Modules.Users.Infrastructure.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.IdentityId)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(u => u.IdentityId).IsUnique();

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
                .HasColumnName("phone_number")
                .HasMaxLength(20);
        });

        builder.OwnsOne(u => u.FullName, fullName =>
        {
            fullName.Property(f => f.FirstName)
                .HasColumnName("first_name")
                .IsRequired()
                .HasMaxLength(100);

            fullName.Property(f => f.LastName)
                .HasColumnName("last_name")
                .IsRequired()
                .HasMaxLength(100);

            fullName.Property(f => f.MiddleName)
                .HasColumnName("middle_name")
                .IsRequired()
                .HasMaxLength(100); 
        });

        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.Area)
                .HasColumnName("area")
                .HasMaxLength(200);

            address.Property(a => a.AddressDetails)
                .HasColumnName("address_details")
                .HasMaxLength(200);

            address.Property(a => a.State)
                .HasColumnName("state")
                .HasMaxLength(100);

            address.Property(a => a.Landmark)
                .HasColumnName("landmark")
                .HasMaxLength(200);

            address.Property(a => a.PostalCode)
                .HasColumnName("postal_code");

            address.Property(a => a.LGA)
                .HasColumnName("lga")
                .HasMaxLength(20);
        });
    }
}
