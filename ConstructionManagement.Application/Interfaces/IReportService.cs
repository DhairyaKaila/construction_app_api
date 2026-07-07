namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Report service interface
/// </summary>
public interface IReportService
{
    Task<object> GetCurrentStockReportAsync();
    Task<object> GetMaterialLedgerAsync(int? siteId, int? materialId, DateTime? fromDate, DateTime? toDate);
    Task<object> GetVendorPaymentReportAsync(int? vendorId, DateTime? fromDate, DateTime? toDate);
    Task<object> GetMaterialConsumptionReportAsync(int? siteId, int? materialId, DateTime? fromDate, DateTime? toDate);
    Task<object> GetSiteWiseStockReportAsync();
}
