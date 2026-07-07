using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace construction_app_api.Controllers;

/// <summary>
/// Material receipt controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialReceiptController : ControllerBase
{
    private readonly IMaterialReceiptService _materialReceiptService;

    public MaterialReceiptController(IMaterialReceiptService materialReceiptService)
    {
        _materialReceiptService = materialReceiptService;
    }

    /// <summary>
    /// Get all material receipts with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<MaterialReceiptResponseDto>>> GetAll(
        int pageNumber = 1,
        int pageSize = 5,
        int? siteId = null)
    {
        Console.WriteLine($"[MaterialReceiptController] GetAll called - pageNumber: {pageNumber}, pageSize: {pageSize}, siteId: {siteId}");

        if (pageNumber <= 0 || pageSize <= 0)
        {
            return BadRequest("PageNumber and PageSize must be greater than 0");
        }

        if (siteId.HasValue && siteId <= 0)
        {
            return BadRequest("SiteID must be greater than 0");
        }

        var result = await _materialReceiptService.GetPagedAsync(pageNumber, pageSize, siteId);
        Console.WriteLine($"[MaterialReceiptController] GetAll result - TotalRecords: {result.TotalRecords}, Data.Count: {result.Data.Count()}");
        
        // Print each material receipt data
        foreach (var receipt in result.Data)
        {
            Console.WriteLine($"[MaterialReceiptController] ReceiptID: {receipt.ReceiptID}, ReceiptNumber: {receipt.ReceiptNumber}, SiteID: {receipt.SiteID}, MaterialName: {receipt.MaterialName}, Quantity: {receipt.Quantity}, ReceiptDate: {receipt.ReceiptDate}");
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Search material receipts with pagination
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<SearchPagedResponse<MaterialReceiptResponseDto>>> Search(
        [FromQuery] string keyword,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 5,
        [FromQuery] int? siteId = null)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest("Keyword is required for search");
        }
        
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 5;
        
        var result = await _materialReceiptService.SearchAsync(keyword, pageNumber, pageSize, siteId);
        return Ok(result);
    }

    /// <summary>
    /// Get material receipt analysis with summary
    /// </summary>
    /// <remarks>
    /// Returns material receipt data along with overall Amount and Quantity summary.
    /// All filters are optional and can be combined.
    /// 
    /// Sample request:
    /// 
    ///     GET /api/MaterialReceipt/analysis
    ///     GET /api/MaterialReceipt/analysis?vendorID=10
    ///     GET /api/MaterialReceipt/analysis?materialID=21
    ///     GET /api/MaterialReceipt/analysis?vendorID=10&amp;materialID=21&amp;startDate=2026-06-01&amp;endDate=2026-06-30
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "totalAmount": 250000.50,
    ///       "totalQuantity": 4500,
    ///       "data": [
    ///         {
    ///           "receiptID": 1,
    ///           "receiptNumber": "REC-001",
    ///           "receiptDate": "2026-06-23T00:00:00",
    ///           "siteID": 125,
    ///           "siteName": "Site A",
    ///           "vendorID": 10,
    ///           "vendorName": "ABC Vendor",
    ///           "materialID": 21,
    ///           "materialName": "Cement",
    ///           "quantity": 100,
    ///           "rate": 50,
    ///           "gst": 18,
    ///           "amount": 5900,
    ///           "invoiceNumber": "INV001",
    ///           "invoiceDate": "2026-06-23T00:00:00",
    ///           "challanNumber": "CH001",
    ///           "challanDate": "2026-06-23T00:00:00",
    ///           "vehicleNumber": "GJ01AB1234",
    ///           "remarks": "Test",
    ///           "challanPhoto": "uploads/material-receipt/photo.jpg",
    ///           "isApproved": true,
    ///           "approvedByUserID": 18,
    ///           "approvedByUserName": "Admin",
    ///           "approvedDate": "2026-06-23T00:00:00",
    ///           "createdDate": "2026-06-23T00:00:00",
    ///           "modifiedDate": "2026-06-23T00:00:00"
    ///         }
    ///       ]
    ///     }
    /// </remarks>
    /// <param name="vendorID">Optional filter by vendor ID</param>
    /// <param name="materialID">Optional filter by material ID</param>
    /// <param name="startDate">Optional start date filter (inclusive)</param>
    /// <param name="endDate">Optional end date filter (inclusive)</param>
    /// <param name="siteId">Optional filter by site ID</param>
    /// <returns>Material receipt analysis with summary and data</returns>
    [HttpGet("analysis")]
    public async Task<ActionResult<MaterialReceiptAnalysisResponseDto>> GetAnalysis(
        [FromQuery] int? vendorID = null,
        [FromQuery] int? materialID = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? siteId = null)
    {
        if (vendorID.HasValue && vendorID <= 0)
        {
            return BadRequest("VendorID must be greater than 0");
        }
        
        if (materialID.HasValue && materialID <= 0)
        {
            return BadRequest("MaterialID must be greater than 0");
        }
        
        if (siteId.HasValue && siteId <= 0)
        {
            return BadRequest("SiteID must be greater than 0");
        }
        
        if (startDate.HasValue && endDate.HasValue && startDate > endDate)
        {
            return BadRequest("StartDate must be less than or equal to EndDate");
        }
        
        var result = await _materialReceiptService.GetAnalysisAsync(vendorID, materialID, startDate, endDate, siteId);
        return Ok(result);
    }

    /// <summary>
    /// Get material receipt analysis grouped by vendor and material
    /// </summary>
    /// <remarks>
    /// Returns material receipt data grouped by vendor, with each vendor containing their materials and summary.
    /// All filters are optional and can be combined.
    /// 
    /// Sample request:
    /// 
    ///     GET /api/MaterialReceipt/analysis/grouped
    ///     GET /api/MaterialReceipt/analysis/grouped?vendorID=10
    ///     GET /api/MaterialReceipt/analysis/grouped?materialID=21
    ///     GET /api/MaterialReceipt/analysis/grouped?vendorID=10&amp;materialID=21&amp;startDate=2026-06-01&amp;endDate=2026-06-30
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "totalAmount": 250000.50,
    ///       "totalQuantity": 4500,
    ///       "data": [
    ///         {
    ///           "vendorID": 10,
    ///           "vendorName": "ABC Vendor",
    ///           "totalQuantity": 3000,
    ///           "totalAmount": 150000.50,
    ///           "materials": [
    ///             {
    ///               "materialID": 21,
    ///               "materialName": "Cement",
    ///               "quantity": 2000,
    ///               "amount": 100000
    ///             },
    ///             {
    ///               "materialID": 22,
    ///               "materialName": "Steel",
    ///               "quantity": 1000,
    ///               "amount": 50000.50
    ///             }
    ///           ]
    ///         }
    ///       ]
    ///     }
    /// </remarks>
    /// <param name="vendorID">Optional filter by vendor ID</param>
    /// <param name="materialID">Optional filter by material ID</param>
    /// <param name="startDate">Optional start date filter (inclusive)</param>
    /// <param name="endDate">Optional end date filter (inclusive)</param>
    /// <param name="siteId">Optional filter by site ID</param>
    /// <returns>Material receipt analysis grouped by vendor with materials</returns>
    [HttpGet("analysis/grouped")]
    public async Task<ActionResult<MaterialReceiptGroupedAnalysisResponseDto>> GetGroupedAnalysis(
        [FromQuery] int? vendorID = null,
        [FromQuery] int? materialID = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? siteId = null)
    {
        if (vendorID.HasValue && vendorID <= 0)
        {
            return BadRequest("VendorID must be greater than 0");
        }
        
        if (materialID.HasValue && materialID <= 0)
        {
            return BadRequest("MaterialID must be greater than 0");
        }
        
        if (siteId.HasValue && siteId <= 0)
        {
            return BadRequest("SiteID must be greater than 0");
        }
        
        if (startDate.HasValue && endDate.HasValue && startDate > endDate)
        {
            return BadRequest("StartDate must be less than or equal to EndDate");
        }
        
        var result = await _materialReceiptService.GetGroupedAnalysisAsync(vendorID, materialID, startDate, endDate, siteId);
        return Ok(result);
    }

    /// <summary>
    /// Get quick analysis for a site
    /// </summary>
    /// <remarks>
    /// Returns material summary grouped by material and unit for a specific site.
    /// 
    /// Sample request:
    /// 
    ///     GET /api/MaterialReceipt/quick-analysis?siteId=125
    /// 
    /// Sample response:
    /// 
    ///     {
    ///       "totalAmount": 1200,
    ///       "data": [
    ///         {
    ///           "materialName": "sand",
    ///           "quantity": 6,
    ///           "amount": 500,
    ///           "unit": "kg"
    ///         },
    ///         {
    ///           "materialName": "stone",
    ///           "quantity": 3,
    ///           "amount": 100,
    ///           "unit": "bag"
    ///         },
    ///         {
    ///           "materialName": "sand",
    ///           "quantity": 7,
    ///           "amount": 600,
    ///           "unit": "bag"
    ///         }
    ///       ]
    ///     }
    /// </remarks>
    /// <param name="siteId">Site ID to analyze</param>
    /// <returns>Quick analysis with total amount and grouped material data</returns>
    [HttpGet("quick-analysis")]
    public async Task<ActionResult<MaterialReceiptQuickAnalysisResponseDto>> GetQuickAnalysis([FromQuery] int siteId)
    {
        if (siteId <= 0)
        {
            return BadRequest("SiteID must be greater than 0");
        }

        var result = await _materialReceiptService.GetQuickAnalysisAsync(siteId);
        return Ok(result);
    }

    /// <summary>
    /// Get material receipt by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MaterialReceiptResponseDto>> GetById(int id)
    {
        var result = await _materialReceiptService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create new material receipt
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MaterialReceiptResponseDto>> Create([FromBody] CreateMaterialReceiptDto dto)
    {
        var result = await _materialReceiptService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.ReceiptID }, result);
    }

    /// <summary>
    /// Update material receipt
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<MaterialReceiptResponseDto>> Update(int id, [FromBody] UpdateMaterialReceiptDto dto)
    {
        var result = await _materialReceiptService.UpdateAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete material receipt
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _materialReceiptService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Approve material receipt
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<MaterialReceiptResponseDto>> Approve(int id, [FromBody] ApproveMaterialReceiptDto dto)
    {
        var result = await _materialReceiptService.ApproveAsync(id, dto);
        return Ok(result);
    }
}
