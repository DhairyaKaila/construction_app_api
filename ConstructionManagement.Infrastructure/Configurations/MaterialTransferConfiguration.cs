using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Material transfer entity configuration
/// </summary>
public class MaterialTransferConfiguration : IEntityTypeConfiguration<MaterialTransfer>
{
    public void Configure(EntityTypeBuilder<MaterialTransfer> builder)
    {
        builder.ToTable("OPE_MaterialTransfer");

        builder.HasKey(e => e.TransferID);

        builder.Property(e => e.TransferID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.TransferNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.TransferNumber)
            .IsUnique();

        builder.Property(e => e.TransferDate)
            .IsRequired();

        builder.HasIndex(e => e.TransferDate);

        builder.Property(e => e.FromSiteID)
            .IsRequired();

        builder.HasIndex(e => e.FromSiteID);

        builder.Property(e => e.ToSiteID)
            .IsRequired();

        builder.HasIndex(e => e.ToSiteID);

        builder.Property(e => e.MaterialID)
            .IsRequired();

        builder.HasIndex(e => e.MaterialID);

        builder.Property(e => e.Quantity)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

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
        builder.HasOne(e => e.FromSite)
            .WithMany(e => e.FromMaterialTransfers)
            .HasForeignKey(e => e.FromSiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ToSite)
            .WithMany(e => e.ToMaterialTransfers)
            .HasForeignKey(e => e.ToSiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Material)
            .WithMany(e => e.MaterialTransfers)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ApprovedByUser)
            .WithMany(e => e.ApprovedMaterialTransfers)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
