using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using construction_app_api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Unit controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UnitController : ControllerBase
{
    private readonly IUnitService _unitService;

    public UnitController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    /// <summary>
    /// Get all units
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UnitResponseDto>>> GetAll()
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _unitService.GetAllAsync(loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Get unit by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UnitResponseDto>> GetById(int id)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _unitService.GetByIdAsync(id, loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Create new unit
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UnitResponseDto>> Create([FromBody] CreateUnitDto dto)
    {
        var result = await _unitService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.UnitID }, result);
    }

    /// <summary>
    /// Update unit
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<UnitResponseDto>> Update(int id, [FromBody] UpdateUnitDto dto)
    {
        var result = await _unitService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete unit
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _unitService.DeleteAsync(id);
        return NoContent();
    }
}
