using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Attachment service interface
/// </summary>
public interface IAttachmentService
{
    Task<AttachmentResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<AttachmentResponseDto>> GetAllAsync();
    Task<IEnumerable<AttachmentResponseDto>> GetByEntityAsync(EntityType entityType, int entityId);
    Task<AttachmentResponseDto> UploadAsync(IFormFile file, EntityType entityType, int entityId, int? uploadedByUserId);
    Task<bool> DeleteAsync(int id);
}
