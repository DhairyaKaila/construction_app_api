using ConstructionManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Controllers;

/// <summary>
/// Report controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// Get current stock report
    /// </summary>
    [HttpGet("current-stock")]
    public async Task<ActionResult> GetCurrentStock()
    {
        var result = await _reportService.GetCurrentStockReportAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get material ledger
    /// </summary>
    [HttpGet("material-ledger")]
    public async Task<ActionResult> GetMaterialLedger([FromQuery] int? siteId, [FromQuery] int? materialId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _reportService.GetMaterialLedgerAsync(siteId, materialId, fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get vendor payment report
    /// </summary>
    [HttpGet("vendor-payment")]
    public async Task<ActionResult> GetVendorPayment([FromQuery] int? vendorId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _reportService.GetVendorPaymentReportAsync(vendorId, fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get material consumption report
    /// </summary>
    [HttpGet("material-consumption")]
    public async Task<ActionResult> GetMaterialConsumption([FromQuery] int? siteId, [FromQuery] int? materialId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _reportService.GetMaterialConsumptionReportAsync(siteId, materialId, fromDate, toDate);
        return Ok(result);
    }

    /// <summary>
    /// Get site wise stock report
    /// </summary>
    [HttpGet("site-stock")]
    public async Task<ActionResult> GetSiteWiseStock()
    {
        var result = await _reportService.GetSiteWiseStockReportAsync();
        return Ok(result);
    }
}
