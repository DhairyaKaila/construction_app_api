using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Vendor payment entity configuration
/// </summary>
public class VendorPaymentConfiguration : IEntityTypeConfiguration<VendorPayment>
{
    public void Configure(EntityTypeBuilder<VendorPayment> builder)
    {
        builder.ToTable("OPE_VendorPayment");

        builder.HasKey(e => e.PaymentID);

        builder.Property(e => e.PaymentID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.PaymentNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.PaymentNumber)
            .IsUnique();

        builder.Property(e => e.PaymentDate)
            .IsRequired();

        builder.HasIndex(e => e.PaymentDate);

        builder.Property(e => e.VendorID)
            .IsRequired();

        builder.HasIndex(e => e.VendorID);

        builder.Property(e => e.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.PaymentMode)
            .IsRequired();

        builder.HasIndex(e => e.PaymentMode);

        builder.Property(e => e.ReferenceNumber)
            .HasMaxLength(50);

        builder.Property(e => e.BankName)
            .HasMaxLength(100);

        builder.Property(e => e.BranchName)
            .HasMaxLength(100);

        builder.Property(e => e.AccountNumber)
            .HasMaxLength(20);

        builder.Property(e => e.Remarks);

        builder.Property(e => e.IsApproved)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(e => e.ApprovedByUserID);

        builder.Property(e => e.ApprovedDate);

        builder.Property(e => e.CreatedByUserID);

        builder.Property(e => e.ModifiedByUserID);

        builder.Property(e => e.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.ModifiedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasOne(e => e.Vendor)
            .WithMany(e => e.VendorPayments)
            .HasForeignKey(e => e.VendorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ApprovedByUser)
            .WithMany(e => e.ApprovedVendorPayments)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
