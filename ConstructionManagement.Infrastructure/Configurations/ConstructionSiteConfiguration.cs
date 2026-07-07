using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Construction site entity configuration
/// </summary>
public class ConstructionSiteConfiguration : IEntityTypeConfiguration<ConstructionSite>
{
    public void Configure(EntityTypeBuilder<ConstructionSite> builder)
    {
        builder.ToTable("MST_ConstructionSite");

        builder.HasKey(e => e.SiteID);

        builder.Property(e => e.SiteID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.SiteName)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(e => e.SiteName);

        builder.Property(e => e.SiteCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.SiteCode)
            .IsUnique();

        builder.Property(e => e.Address);

        builder.Property(e => e.City)
            .HasMaxLength(100);

        builder.HasIndex(e => e.City);

        builder.Property(e => e.State)
            .HasMaxLength(100);

        builder.Property(e => e.Pincode)
            .HasMaxLength(10);

        builder.Property(e => e.ContactPerson)
            .HasMaxLength(100);

        builder.Property(e => e.ContactNumber)
            .HasMaxLength(20);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedByUserID)
            .HasColumnType("bigint");

        builder.Property(e => e.ModifiedByUserID)
            .HasColumnType("bigint");

        builder.Property(e => e.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.ModifiedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasMany(e => e.UserWiseConstructionSites)
            .WithOne(e => e.ConstructionSite)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.MaterialReceipts)
            .WithOne(e => e.ConstructionSite)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.FromMaterialTransfers)
            .WithOne(e => e.FromSite)
            .HasForeignKey(e => e.FromSiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ToMaterialTransfers)
            .WithOne(e => e.ToSite)
            .HasForeignKey(e => e.ToSiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.MaterialConsumptions)
            .WithOne(e => e.ConstructionSite)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ICJEntries)
            .WithOne(e => e.ConstructionSite)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
