using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Work type entity configuration
/// </summary>
public class WorkTypeConfiguration : IEntityTypeConfiguration<WorkType>
{
    public void Configure(EntityTypeBuilder<WorkType> builder)
    {
        builder.ToTable("MST_WorkTypes");

        builder.HasKey(e => e.WorkTypeID);

        builder.Property(e => e.WorkTypeID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.WorkTypeName)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(e => e.WorkTypeName);

        builder.Property(e => e.WorkTypeCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.WorkTypeCode)
            .IsUnique();

        builder.Property(e => e.Description);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedByUserID)
            .IsRequired(false);

        builder.Property(e => e.ModifiedByUserID)
            .IsRequired(false);

        builder.Property(e => e.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.ModifiedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasMany(e => e.MaterialConsumptions)
            .WithOne(e => e.WorkType)
            .HasForeignKey(e => e.WorkTypeID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
