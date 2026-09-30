using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Temporary Vercel test controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TempVercelController : ControllerBase
{
    private readonly IUserService _userService;

    public TempVercelController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Get all users (no authentication required)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
    {
        var result = await _userService.GetAllAsync();
        return Ok(result);
    }
}
