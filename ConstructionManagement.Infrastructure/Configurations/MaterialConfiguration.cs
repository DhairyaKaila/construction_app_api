using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Material entity configuration
/// </summary>
public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("MST_Material");

        builder.HasKey(e => e.MaterialID);

        builder.Property(e => e.MaterialID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.MaterialName)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(e => e.MaterialName);

        builder.Property(e => e.MaterialCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.MaterialCode)
            .IsUnique();

        builder.Property(e => e.Description);

        builder.Property(e => e.Category)
            .HasMaxLength(100);

        builder.HasIndex(e => e.Category);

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
            .WithOne(e => e.Material)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.MaterialTransfers)
            .WithOne(e => e.Material)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.MaterialConsumptions)
            .WithOne(e => e.Material)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ICJEntries)
            .WithOne(e => e.Material)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
