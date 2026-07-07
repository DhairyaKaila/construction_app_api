using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// User wise construction site entity configuration
/// </summary>
public class UserWiseConstructionSiteConfiguration : IEntityTypeConfiguration<UserWiseConstructionSite>
{
    public void Configure(EntityTypeBuilder<UserWiseConstructionSite> builder)
    {
        builder.ToTable("MST_UserWiseConstructionSite");

        builder.HasKey(e => e.UserSiteID);

        builder.Property(e => e.UserSiteID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.UserID)
            .IsRequired();

        builder.HasIndex(e => e.UserID);

        builder.Property(e => e.SiteID)
            .IsRequired();

        builder.HasIndex(e => e.SiteID);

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

        // Configure unique constraint on UserID and SiteID
        builder.HasIndex(e => new { e.UserID, e.SiteID })
            .IsUnique();

        // Configure navigation properties
        builder.HasOne(e => e.User)
            .WithMany(e => e.UserWiseConstructionSites)
            .HasForeignKey(e => e.UserID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.ConstructionSite)
            .WithMany(e => e.UserWiseConstructionSites)
            .HasForeignKey(e => e.SiteID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
