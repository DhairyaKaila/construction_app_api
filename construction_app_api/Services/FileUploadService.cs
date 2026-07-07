using construction_app_api.DTOs;
using construction_app_api.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace construction_app_api.Services;

/// <summary>
/// File upload service implementation
/// </summary>
public class FileUploadService : IFileUploadService
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IConfiguration _configuration;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public FileUploadService(IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
    {
        _webHostEnvironment = webHostEnvironment;
        _configuration = configuration;
    }

    public async Task<FileUploadResponseDto> UploadImageAsync(IFormFile file, string entityType)
    {
        // Validate file
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("File is required");
        }

        // Validate file size
        if (file.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException($"File size exceeds maximum limit of {MaxFileSizeBytes / (1024 * 1024)} MB");
        }

        // Validate file extension
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException($"Invalid file extension. Allowed extensions: {string.Join(", ", AllowedExtensions)}");
        }

        // Create upload directory
        var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", entityType.ToLowerInvariant());
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        // Generate unique filename
        var fileName = $"{entityType.ToLowerInvariant()}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
        var filePath = Path.Combine(uploadPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Generate relative path for database storage
        var relativePath = $"uploads/{entityType.ToLowerInvariant()}/{fileName}";

        // Generate file URL
        var baseUrl = _configuration["ApiBaseUrl"] ?? "http://localhost:5250";
        var fileUrl = $"{baseUrl}/{relativePath.Replace("\\", "/")}";

        return new FileUploadResponseDto
        {
            FileName = fileName,
            FilePath = relativePath,
            FileUrl = fileUrl,
            FileSize = file.Length,
            ContentType = file.ContentType
        };
    }
}
