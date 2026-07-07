using construction_app_api.DTOs;
using construction_app_api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// File upload controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FileUploadController : ControllerBase
{
    private readonly IFileUploadService _fileUploadService;

    public FileUploadController(IFileUploadService fileUploadService)
    {
        _fileUploadService = fileUploadService;
    }

    /// <summary>
    /// Upload image file for a specific entity type
    /// </summary>
    /// <param name="entityType">Entity type (e.g., material-receipt, material-transfer)</param>
    /// <param name="file">Image file to upload</param>
    /// <returns>File upload response with file path and URL</returns>
    [HttpPost("{entityType}")]
    public async Task<ActionResult<FileUploadResponseDto>> UploadImage(string entityType, IFormFile file)
    {
        try
        {
            var result = await _fileUploadService.UploadImageAsync(file, entityType);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
