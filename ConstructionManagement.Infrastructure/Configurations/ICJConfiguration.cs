using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// ICJ entity configuration
/// </summary>
public class ICJConfiguration : IEntityTypeConfiguration<ICJ>
{
    public void Configure(EntityTypeBuilder<ICJ> builder)
    {
        builder.ToTable("OPE_ICJ");

        builder.HasKey(e => e.ICJID);

        builder.Property(e => e.ICJID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.TransactionDate)
            .IsRequired();

        builder.HasIndex(e => e.TransactionDate);

        builder.Property(e => e.SiteID)
            .IsRequired();

        builder.HasIndex(e => e.SiteID);

        builder.Property(e => e.MaterialID)
            .IsRequired();

        builder.HasIndex(e => e.MaterialID);

        builder.Property(e => e.TransactionType)
            .IsRequired();

        builder.HasIndex(e => e.TransactionType);

        builder.Property(e => e.ReferenceID)
            .IsRequired();

        builder.HasIndex(e => e.ReferenceID);

        builder.Property(e => e.ReferenceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.ReferenceNumber);

        builder.Property(e => e.InwardQuantity)
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.OutwardQuantity)
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.BalanceQuantity)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.Remarks);

        builder.Property(e => e.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasOne(e => e.ConstructionSite)
            .WithMany(e => e.ICJEntries)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Material)
            .WithMany(e => e.ICJEntries)
            .HasForeignKey(e => e.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
