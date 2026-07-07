using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Material consumption controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialConsumptionController : ControllerBase
{
    private readonly IMaterialConsumptionService _materialConsumptionService;

    public MaterialConsumptionController(IMaterialConsumptionService materialConsumptionService)
    {
        _materialConsumptionService = materialConsumptionService;
    }

    /// <summary>
    /// Get all material consumptions
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialConsumptionResponseDto>>> GetAll()
    {
        var result = await _materialConsumptionService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get material consumption by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialConsumptionResponseDto>> GetById(int id)
    {
        var result = await _materialConsumptionService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create new material consumption
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MaterialConsumptionResponseDto>> Create([FromBody] CreateMaterialConsumptionDto dto)
    {
        var result = await _materialConsumptionService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.ConsumptionID }, result);
    }

    /// <summary>
    /// Update material consumption
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<MaterialConsumptionResponseDto>> Update(int id, [FromBody] UpdateMaterialConsumptionDto dto)
    {
        var result = await _materialConsumptionService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete material consumption
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _materialConsumptionService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Approve material consumption
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<MaterialConsumptionResponseDto>> Approve(int id, [FromBody] ApproveMaterialConsumptionDto dto)
    {
        var result = await _materialConsumptionService.ApproveAsync(id, dto);
        return Ok(result);
    }
}
