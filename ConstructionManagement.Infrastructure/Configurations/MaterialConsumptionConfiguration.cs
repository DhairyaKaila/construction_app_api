using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Material consumption entity configuration
/// </summary>
public class MaterialConsumptionConfiguration : IEntityTypeConfiguration<MaterialConsumption>
{
    public void Configure(EntityTypeBuilder<MaterialConsumption> builder)
    {
        builder.ToTable("OPE_MaterialConsumption");

        builder.HasKey(e => e.ConsumptionID);

        builder.Property(e => e.ConsumptionID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.ConsumptionNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ConsumptionNumber)
            .IsUnique();

        builder.Property(e => e.ConsumptionDate)
            .IsRequired();

        builder.HasIndex(e => e.ConsumptionDate);

        builder.Property(e => e.SiteID)
            .IsRequired();

        builder.HasIndex(e => e.SiteID);

        builder.Property(e => e.MaterialID)
            .IsRequired();

        builder.HasIndex(e => e.MaterialID);

        builder.Property(e => e.WorkTypeID);

        builder.HasIndex(e => e.WorkTypeID);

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
        builder.HasOne(e => e.ConstructionSite)
            .WithMany(e => e.MaterialConsumptions)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Material)
            .WithMany(e => e.MaterialConsumptions)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.WorkType)
            .WithMany(e => e.MaterialConsumptions)
            .HasForeignKey(e => e.WorkTypeID)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.ApprovedByUser)
            .WithMany(e => e.ApprovedMaterialConsumptions)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
