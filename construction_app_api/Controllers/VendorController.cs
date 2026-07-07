using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Application.Validators;
using construction_app_api.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Vendor controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VendorController : ControllerBase
{
    private readonly IVendorService _vendorService;
    private readonly IValidator<CreateVendorDto> _createVendorValidator;
    private readonly IValidator<UpdateVendorDto> _updateVendorValidator;

    public VendorController(IVendorService vendorService, IValidator<CreateVendorDto> createVendorValidator, IValidator<UpdateVendorDto> updateVendorValidator)
    {
        _vendorService = vendorService;
        _createVendorValidator = createVendorValidator;
        _updateVendorValidator = updateVendorValidator;
    }

    /// <summary>
    /// Get all vendors
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendorResponseDto>>> GetAll()
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _vendorService.GetAllAsync(loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Get vendor by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<VendorResponseDto>> GetById(int id)
    {
        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        var result = await _vendorService.GetByIdAsync(id, loggedInUserId);
        return Ok(result);
    }

    /// <summary>
    /// Create new vendor
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<VendorResponseDto>> Create([FromBody] CreateVendorDto dto)
    {
        var validationResult = await _createVendorValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                status = false,
                message = validationResult.Errors.First().ErrorMessage
            });
        }

        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        dto.CreatedByUserID = loggedInUserId;
        dto.ModifiedByUserID = loggedInUserId;

        var result = await _vendorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.VendorID }, result);
    }

    /// <summary>
    /// Update vendor
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<VendorResponseDto>> Update(int id, [FromBody] UpdateVendorDto dto)
    {
        var validationResult = await _updateVendorValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                status = false,
                message = validationResult.Errors.First().ErrorMessage
            });
        }

        if (!User.TryGetUserId(out var loggedInUserId))
        {
            return Unauthorized("Unable to resolve user from JWT token.");
        }

        dto.ModifiedByUserID = loggedInUserId;

        var result = await _vendorService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete vendor
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _vendorService.DeleteAsync(id);
        return NoContent();
    }
}
