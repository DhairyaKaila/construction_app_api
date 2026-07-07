using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Material transfer controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialTransferController : ControllerBase
{
    private readonly IMaterialTransferService _materialTransferService;

    public MaterialTransferController(IMaterialTransferService materialTransferService)
    {
        _materialTransferService = materialTransferService;
    }

    /// <summary>
    /// Get all material transfers
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialTransferResponseDto>>> GetAll()
    {
        var result = await _materialTransferService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get material transfer by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialTransferResponseDto>> GetById(int id)
    {
        var result = await _materialTransferService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create new material transfer
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MaterialTransferResponseDto>> Create([FromBody] CreateMaterialTransferDto dto)
    {
        var result = await _materialTransferService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.TransferID }, result);
    }

    /// <summary>
    /// Update material transfer
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<MaterialTransferResponseDto>> Update(int id, [FromBody] UpdateMaterialTransferDto dto)
    {
        var result = await _materialTransferService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete material transfer
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _materialTransferService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Approve material transfer
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<MaterialTransferResponseDto>> Approve(int id, [FromBody] ApproveMaterialTransferDto dto)
    {
        var result = await _materialTransferService.ApproveAsync(id, dto);
        return Ok(result);
    }
}
