using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Attachment controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttachmentController : ControllerBase
{
    private readonly IAttachmentService _attachmentService;

    public AttachmentController(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    /// <summary>
    /// Get all attachments
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttachmentResponseDto>>> GetAll()
    {
        var result = await _attachmentService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get attachment by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AttachmentResponseDto>> GetById(int id)
    {
        var result = await _attachmentService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Get attachments by entity
    /// </summary>
    [HttpGet("by-entity")]
    public async Task<ActionResult<IEnumerable<AttachmentResponseDto>>> GetByEntity([FromQuery] EntityType entityType, [FromQuery] int entityId)
    {
        var result = await _attachmentService.GetByEntityAsync(entityType, entityId);
        return Ok(result);
    }

    /// <summary>
    /// Upload file
    /// </summary>
    [HttpPost("upload")]
    public async Task<ActionResult<AttachmentResponseDto>> Upload(IFormFile file, [FromQuery] EntityType entityType, [FromQuery] int entityId)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        int? userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : null;

        var result = await _attachmentService.UploadAsync(file, entityType, entityId, userId);
        return Ok(result);
    }

    /// <summary>
    /// Delete attachment
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _attachmentService.DeleteAsync(id);
        return NoContent();
    }
}
