using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Material receipt entity configuration
/// </summary>
public class MaterialReceiptConfiguration : IEntityTypeConfiguration<MaterialReceipt>
{
    public void Configure(EntityTypeBuilder<MaterialReceipt> builder)
    {
        builder.ToTable("OPE_MaterialReceipt");

        builder.HasKey(e => e.ReceiptID);

        builder.Property(e => e.ReceiptID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.ReceiptNumber)
            .HasColumnName("ReceiptNumber")
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ReceiptNumber)
            .IsUnique();

        builder.Property(e => e.ReceiptDate)
            .IsRequired();

        builder.HasIndex(e => e.ReceiptDate);

        builder.Property(e => e.SiteID)
            .IsRequired();

        builder.HasIndex(e => e.SiteID);

        builder.Property(e => e.VendorID)
            .IsRequired();

        builder.HasIndex(e => e.VendorID);

        builder.Property(e => e.MaterialID)
            .IsRequired();

        builder.HasIndex(e => e.MaterialID);

        builder.Property(e => e.UnitID)
            .IsRequired();

        builder.HasIndex(e => e.UnitID);

        builder.Property(e => e.Quantity)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.Rate)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.GST)
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.Amount)
            .HasColumnType("decimal(18,2)")
            .HasComputedColumnSql("`Quantity` * `Rate` * (1 + IFNULL(`GST`, 0) / 100)", stored: true);

        builder.Property(e => e.InvoiceNumber)
            .HasMaxLength(50);

        builder.HasIndex(e => e.InvoiceNumber);

        builder.Property(e => e.InvoiceDate);

        builder.Property(e => e.ChallanNumber)
            .HasMaxLength(50);

        builder.Property(e => e.ChallanDate);

        builder.Property(e => e.VehicleNumber)
            .HasMaxLength(20);

        builder.Property(e => e.Remarks);

        builder.Property(e => e.ChallanPhoto)
            .HasMaxLength(500);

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
        builder.HasOne(e => e.ConstructionSite)
            .WithMany(e => e.MaterialReceipts)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Vendor)
            .WithMany(e => e.MaterialReceipts)
            .HasForeignKey(e => e.VendorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Material)
            .WithMany(e => e.MaterialReceipts)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Unit)
            .WithMany()
            .HasForeignKey(e => e.UnitID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ApprovedByUser)
            .WithMany(e => e.ApprovedMaterialReceipts)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
