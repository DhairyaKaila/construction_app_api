using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using construction_app_api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Construction site controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConstructionSiteController : ControllerBase
{
    private readonly IConstructionSiteService _constructionSiteService;

    public ConstructionSiteController(IConstructionSiteService constructionSiteService)
    {
        _constructionSiteService = constructionSiteService;
    }

    /// <summary>
    /// Get paginated construction sites
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ConstructionSiteResponseDto>>> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 5)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 5;
        
        User.TryGetUserId(out int userId);
        
        var result = await _constructionSiteService.GetPagedAsync(pageNumber, pageSize, userId);
        return Ok(result);
    }

    /// <summary>
    /// Get all construction sites (ID and Name only)
    /// </summary>
    [HttpGet("simple")]
    public async Task<ActionResult<IEnumerable<ConstructionSiteSimpleDto>>> GetAllSimple()
    {
        User.TryGetUserId(out int userId);
        
        var result = await _constructionSiteService.GetAllSimpleAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Search construction sites with pagination
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<SearchPagedResponse<ConstructionSiteResponseDto>>> Search(
        [FromQuery] string keyword,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 5)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest("Keyword is required for search");
        }
        
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 5;
        
        var result = await _constructionSiteService.SearchAsync(keyword, pageNumber, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Get construction site by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ConstructionSiteResponseDto>> GetById(int id)
    {
        var result = await _constructionSiteService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create new construction site
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ConstructionSiteResponseDto>> Create([FromBody] CreateConstructionSiteDto dto)
    {
        var result = await _constructionSiteService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.SiteID }, result);
    }

    /// <summary>
    /// Update construction site
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ConstructionSiteResponseDto>> Update(int id, [FromBody] UpdateConstructionSiteDto dto)
    {
        var result = await _constructionSiteService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete construction site
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _constructionSiteService.DeleteAsync(id);
        return NoContent();
    }
}
