using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// User entity configuration
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("SEC_User");

        builder.HasKey(e => e.UserID);

        builder.Property(e => e.UserID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.Username)
            .IsUnique();

        builder.Property(e => e.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(e => e.Email)
            .IsUnique();

        builder.Property(e => e.Mobile)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(e => e.Mobile)
            .IsUnique();

        builder.Property(e => e.Role)
            .IsRequired();

        builder.HasIndex(e => e.Role);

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
        builder.HasMany(e => e.UserWiseConstructionSites)
            .WithOne(e => e.User)
            .HasForeignKey(e => e.UserID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.ApprovedMaterialReceipts)
            .WithOne(e => e.ApprovedByUser)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.ApprovedMaterialTransfers)
            .WithOne(e => e.ApprovedByUser)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.ApprovedMaterialConsumptions)
            .WithOne(e => e.ApprovedByUser)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.ApprovedVendorPayments)
            .WithOne(e => e.ApprovedByUser)
            .HasForeignKey(e => e.ApprovedByUserID)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.UploadedAttachments)
            .WithOne(e => e.UploadedByUser)
            .HasForeignKey(e => e.UploadedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
