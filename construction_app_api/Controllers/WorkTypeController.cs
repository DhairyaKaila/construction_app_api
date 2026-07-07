using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using construction_app_api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Work type controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkTypeController : ControllerBase
{
    private readonly IWorkTypeService _workTypeService;

    public WorkTypeController(IWorkTypeService workTypeService)
    {
        _workTypeService = workTypeService;
    }

    /// <summary>
    /// Get all work types
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkTypeResponseDto>>> GetAll()
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _workTypeService.GetAllAsync(loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Get work type by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkTypeResponseDto>> GetById(int id)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _workTypeService.GetByIdAsync(id, loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Create new work type
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<WorkTypeResponseDto>> Create([FromBody] CreateWorkTypeRequest request)
    {
        if (!User.TryGetUserId(out var currentUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }
        // Never trust client-supplied audit ids; persist authenticated user instead.
        request.CreatedByUserID = currentUserId;
        request.ModifiedByUserID = currentUserId;

        var result = await _workTypeService.CreateAsync(request, currentUserId);
        return CreatedAtAction(nameof(GetById), new { id = result.WorkTypeID }, result);
    }

    /// <summary>
    /// Update work type
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<WorkTypeResponseDto>> Update(int id, [FromBody] UpdateWorkTypeDto dto)
    {
        if (!User.TryGetUserId(out var currentUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _workTypeService.UpdateAsync(id, dto, currentUserId);
        return Ok(result);
    }

    /// <summary>
    /// Delete work type
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _workTypeService.DeleteAsync(id);
        return NoContent();
    }
}
