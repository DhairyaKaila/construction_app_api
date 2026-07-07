using ConstructionManagement.Domain.Entities;

namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Attachment create DTO
/// </summary>
public class CreateAttachmentDto
{
    public EntityType EntityType { get; set; }
    public int EntityID { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileType { get; set; } = string.Empty;
}

/// <summary>
/// Attachment response DTO
/// </summary>
public class AttachmentResponseDto
{
    public int AttachmentID { get; set; }
    public EntityType EntityType { get; set; }
    public int EntityID { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string FileType { get; set; } = string.Empty;
    public int? UploadedByUserID { get; set; }
    public string? UploadedByUserName { get; set; }
    public DateTime UploadedDate { get; set; }
}

/// <summary>
/// File upload DTO
/// </summary>
public class FileUploadDto
{
    public EntityType EntityType { get; set; }
    public int EntityID { get; set; }
}
