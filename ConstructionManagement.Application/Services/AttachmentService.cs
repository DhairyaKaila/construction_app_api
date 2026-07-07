using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Attachment service implementation
/// </summary>
public class AttachmentService : IAttachmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly string _uploadPath;

    public AttachmentService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _uploadPath = configuration["UploadPath"] ?? "uploads";
        
        // Ensure upload directory exists
        if (!Directory.Exists(_uploadPath))
        {
            Directory.CreateDirectory(_uploadPath);
        }
    }

    public async Task<AttachmentResponseDto> GetByIdAsync(int id)
    {
        var attachment = await _unitOfWork.Attachments.GetByIdAsync(id);
        if (attachment == null)
        {
            throw new KeyNotFoundException($"Attachment with ID {id} not found");
        }
        return await MapToDtoAsync(attachment);
    }

    public async Task<IEnumerable<AttachmentResponseDto>> GetAllAsync()
    {
        var attachments = await _unitOfWork.Attachments.GetAllAsync();
        var result = new List<AttachmentResponseDto>();
        foreach (var attachment in attachments)
        {
            result.Add(await MapToDtoAsync(attachment));
        }
        return result;
    }

    public async Task<IEnumerable<AttachmentResponseDto>> GetByEntityAsync(EntityType entityType, int entityId)
    {
        var attachments = await _unitOfWork.Attachments.FindAsync(a => a.EntityType == entityType && a.EntityID == entityId);
        var result = new List<AttachmentResponseDto>();
        foreach (var attachment in attachments)
        {
            result.Add(await MapToDtoAsync(attachment));
        }
        return result;
    }

    public async Task<AttachmentResponseDto> UploadAsync(IFormFile file, EntityType entityType, int entityId, int? uploadedByUserId)
    {
        // Validate file size (10 MB max)
        if (file.Length > 10 * 1024 * 1024)
        {
            throw new InvalidOperationException("File size exceeds maximum limit of 10 MB");
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            throw new InvalidOperationException("Invalid file type. Only jpg, jpeg, png, and pdf files are allowed");
        }

        // Generate unique filename
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(_uploadPath, uniqueFileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new Attachment
        {
            EntityType = entityType,
            EntityID = entityId,
            FileName = file.FileName,
            FilePath = filePath,
            FileSize = file.Length,
            FileType = file.ContentType,
            UploadedByUserID = uploadedByUserId,
            UploadedDate = DateTime.UtcNow
        };

        await _unitOfWork.Attachments.AddAsync(attachment);
        return await MapToDtoAsync(attachment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var attachment = await _unitOfWork.Attachments.GetByIdAsync(id);
        if (attachment == null)
        {
            throw new KeyNotFoundException($"Attachment with ID {id} not found");
        }

        // Delete physical file
        if (File.Exists(attachment.FilePath))
        {
            File.Delete(attachment.FilePath);
        }

        await _unitOfWork.Attachments.DeleteAsync(attachment);
        return true;
    }

    private async Task<AttachmentResponseDto> MapToDtoAsync(Attachment attachment)
    {
        var uploadedByUser = attachment.UploadedByUserID.HasValue ? await _unitOfWork.Users.GetByIdAsync(attachment.UploadedByUserID.Value) : null;

        return new AttachmentResponseDto
        {
            AttachmentID = attachment.AttachmentID,
            EntityType = attachment.EntityType,
            EntityID = attachment.EntityID,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            FileSize = attachment.FileSize,
            FileType = attachment.FileType,
            UploadedByUserID = attachment.UploadedByUserID,
            UploadedByUserName = uploadedByUser?.FullName,
            UploadedDate = attachment.UploadedDate
        };
    }
}
