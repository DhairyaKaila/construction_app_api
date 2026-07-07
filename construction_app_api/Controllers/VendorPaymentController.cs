using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Vendor payment controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VendorPaymentController : ControllerBase
{
    private readonly IVendorPaymentService _vendorPaymentService;

    public VendorPaymentController(IVendorPaymentService vendorPaymentService)
    {
        _vendorPaymentService = vendorPaymentService;
    }

    /// <summary>
    /// Get all vendor payments
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendorPaymentResponseDto>>> GetAll()
    {
        var result = await _vendorPaymentService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get vendor payment by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<VendorPaymentResponseDto>> GetById(int id)
    {
        var result = await _vendorPaymentService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create new vendor payment
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<VendorPaymentResponseDto>> Create([FromBody] CreateVendorPaymentDto dto)
    {
        var result = await _vendorPaymentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.PaymentID }, result);
    }

    /// <summary>
    /// Update vendor payment
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<VendorPaymentResponseDto>> Update(int id, [FromBody] UpdateVendorPaymentDto dto)
    {
        var result = await _vendorPaymentService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete vendor payment
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _vendorPaymentService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Approve vendor payment
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<VendorPaymentResponseDto>> Approve(int id, [FromBody] ApproveVendorPaymentDto dto)
    {
        var result = await _vendorPaymentService.ApproveAsync(id, dto);
        return Ok(result);
    }
}
