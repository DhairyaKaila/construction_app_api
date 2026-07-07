using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using construction_app_api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Material controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialController : ControllerBase
{
    private readonly IMaterialService _materialService;

    public MaterialController(IMaterialService materialService)
    {
        _materialService = materialService;
    }

    /// <summary>
    /// Get all materials
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialResponseDto>>> GetAll()
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _materialService.GetAllAsync(loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Get material by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialResponseDto>> GetById(int id)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _materialService.GetByIdAsync(id, loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Create new material
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MaterialResponseDto>> Create([FromBody] CreateMaterialDto dto)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        dto.CreatedByUserID = loggedInUserId;
        dto.ModifiedByUserID = loggedInUserId;

        var result = await _materialService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.MaterialID }, result);
    }

    /// <summary>
    /// Update material
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<MaterialResponseDto>> Update(int id, [FromBody] UpdateMaterialDto dto)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        dto.ModifiedByUserID = loggedInUserId;

        var result = await _materialService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete material
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _materialService.DeleteAsync(id);
        return NoContent();
    }
}
