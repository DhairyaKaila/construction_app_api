using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// User wise construction site controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserWiseConstructionSiteController : ControllerBase
{
    private readonly IUserWiseConstructionSiteService _userWiseConstructionSiteService;

    public UserWiseConstructionSiteController(IUserWiseConstructionSiteService userWiseConstructionSiteService)
    {
        _userWiseConstructionSiteService = userWiseConstructionSiteService;
    }

    /// <summary>
    /// Get all user wise construction sites
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserWiseConstructionSiteResponseDto>>> GetAll()
    {
        var result = await _userWiseConstructionSiteService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get user wise construction site by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserWiseConstructionSiteResponseDto>> GetById(int id)
    {
        var result = await _userWiseConstructionSiteService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Get sites by user ID
    /// </summary>
    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<IEnumerable<UserWiseConstructionSiteResponseDto>>> GetByUserId(int userId)
    {
        var result = await _userWiseConstructionSiteService.GetByUserIdAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get users by site ID
    /// </summary>
    [HttpGet("by-site/{siteId}")]
    public async Task<ActionResult<IEnumerable<UserWiseConstructionSiteResponseDto>>> GetBySiteId(int siteId)
    {
        var result = await _userWiseConstructionSiteService.GetBySiteIdAsync(siteId);
        return Ok(result);
    }

    /// <summary>
    /// Create user wise construction site
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UserWiseConstructionSiteResponseDto>> Create([FromBody] CreateUserWiseConstructionSiteDto dto)
    {
        var result = await _userWiseConstructionSiteService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.UserSiteID }, result);
    }

    /// <summary>
    /// Update user wise construction site
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<UserWiseConstructionSiteResponseDto>> Update(int id, [FromBody] UpdateUserWiseConstructionSiteDto dto)
    {
        var result = await _userWiseConstructionSiteService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete user wise construction site
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _userWiseConstructionSiteService.DeleteAsync(id);
        return NoContent();
    }
}
