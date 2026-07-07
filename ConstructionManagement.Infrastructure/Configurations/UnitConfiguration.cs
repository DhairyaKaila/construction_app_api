using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Unit entity configuration
/// </summary>
public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("MST_Unit");

        builder.HasKey(e => e.UnitID);

        builder.Property(e => e.UnitID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.UnitName)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.UnitName)
            .IsUnique();

        builder.Property(e => e.UnitSymbol)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(e => e.UnitSymbol)
            .IsUnique();

        builder.Property(e => e.Description)
            .HasMaxLength(200);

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
    }
}
