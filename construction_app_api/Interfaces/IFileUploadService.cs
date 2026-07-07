using construction_app_api.DTOs;
using Microsoft.AspNetCore.Http;

namespace construction_app_api.Interfaces;

/// <summary>
/// File upload service interface
/// </summary>
public interface IFileUploadService
{
    /// <summary>
    /// Upload image file for a specific entity type
    /// </summary>
    Task<FileUploadResponseDto> UploadImageAsync(IFormFile file, string entityType);
}
