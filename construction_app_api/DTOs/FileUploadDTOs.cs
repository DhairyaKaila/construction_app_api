namespace construction_app_api.DTOs;

/// <summary>
/// File upload response DTO
/// </summary>
public class FileUploadResponseDto
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
}
