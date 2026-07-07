using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Attachment entity for file uploads
/// </summary>
public class Attachment
{
    [Key]
    public int AttachmentID { get; set; }

    [Required]
    public EntityType EntityType { get; set; }

    [Required]
    public int EntityID { get; set; }

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [Required]
    public long FileSize { get; set; }

    [Required]
    [MaxLength(50)]
    public string FileType { get; set; } = string.Empty;

    public int? UploadedByUserID { get; set; }

    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User? UploadedByUser { get; set; }
}
