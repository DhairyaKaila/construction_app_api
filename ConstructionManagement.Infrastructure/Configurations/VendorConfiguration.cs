using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Vendor entity configuration
/// </summary>
public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("MST_Vendor");

        builder.HasKey(e => e.VendorID);

        builder.Property(e => e.VendorID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.VendorName)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(e => e.VendorName);

        builder.Property(e => e.VendorCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.VendorCode)
            .IsUnique();

        builder.Property(e => e.Address);

        builder.Property(e => e.City)
            .HasMaxLength(100);

        builder.Property(e => e.State)
            .HasMaxLength(100);

        builder.Property(e => e.Pincode)
            .HasMaxLength(10);

        builder.Property(e => e.GSTNumber)
            .HasMaxLength(15);

        builder.HasIndex(e => e.GSTNumber)
            .IsUnique();

        builder.Property(e => e.PANNumber)
            .HasMaxLength(10);

        builder.Property(e => e.ContactPerson)
            .HasMaxLength(100);

        builder.Property(e => e.ContactNumber)
            .HasMaxLength(20);

        builder.Property(e => e.Email)
            .HasMaxLength(100);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedByUserID);

        builder.Property(e => e.ModifiedByUserID);

        builder.Property(e => e.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.ModifiedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasMany(e => e.MaterialReceipts)
            .WithOne(e => e.Vendor)
            .HasForeignKey(e => e.VendorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.VendorPayments)
            .WithOne(e => e.Vendor)
            .HasForeignKey(e => e.VendorID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
