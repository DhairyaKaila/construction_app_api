using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstructionManagement.Infrastructure.Configurations;

/// <summary>
/// Attachment entity configuration
/// </summary>
public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("OPE_Attachment");

        builder.HasKey(e => e.AttachmentID);

        builder.Property(e => e.AttachmentID)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.EntityType)
            .IsRequired();

        builder.HasIndex(e => e.EntityType);

        builder.Property(e => e.EntityID)
            .IsRequired();

        builder.HasIndex(e => e.EntityID);

        builder.Property(e => e.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.FileSize)
            .IsRequired();

        builder.Property(e => e.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.UploadedByUserID);

        builder.HasIndex(e => e.UploadedByUserID);

        builder.Property(e => e.UploadedDate)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Configure navigation properties
        builder.HasOne(e => e.UploadedByUser)
            .WithMany(e => e.UploadedAttachments)
            .HasForeignKey(e => e.UploadedByUserID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
