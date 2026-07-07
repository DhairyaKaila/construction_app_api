namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Material receipt create DTO
/// </summary>
public class CreateMaterialReceiptDto
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public int SiteID { get; set; }
    public int VendorID { get; set; }
    public int MaterialID { get; set; }
    public int UnitID { get; set; }
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal? GST { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public string? ChallanNumber { get; set; }
    public DateTime? ChallanDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
    public string? ChallanPhoto { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Material receipt update DTO
/// </summary>
public class UpdateMaterialReceiptDto
{
    public DateTime ReceiptDate { get; set; }
    public int SiteID { get; set; }
    public int VendorID { get; set; }
    public int MaterialID { get; set; }
    public int UnitID { get; set; }
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal? GST { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public string? ChallanNumber { get; set; }
    public DateTime? ChallanDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
    public string? ChallanPhoto { get; set; }
    public bool IsApproved { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Material receipt response DTO
/// </summary>
public class MaterialReceiptResponseDto
{
    public int ReceiptID { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public int SiteID { get; set; }
    public string? SiteName { get; set; }
    public int VendorID { get; set; }
    public string? VendorName { get; set; }
    public int MaterialID { get; set; }
    public string? MaterialName { get; set; }
    public int UnitID { get; set; }
    public string? UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal? GST { get; set; }
    public decimal? Amount { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public string? ChallanNumber { get; set; }
    public DateTime? ChallanDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
    public string? ChallanPhoto { get; set; }
    public bool IsApproved { get; set; }
    public int? ApprovedByUserID { get; set; }
    public string? ApprovedByUserName { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}

/// <summary>
/// Approve material receipt DTO
/// </summary>
public class ApproveMaterialReceiptDto
{
    public bool IsApproved { get; set; }
}

/// <summary>
/// Material receipt analysis response DTO with summary and data
/// </summary>
public class MaterialReceiptAnalysisResponseDto
{
    /// <summary>
    /// Total amount of all matching records
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Total quantity of all matching records
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// Material receipt data
    /// </summary>
    public List<MaterialReceiptResponseDto> Data { get; set; } = new List<MaterialReceiptResponseDto>();
}

/// <summary>
/// Material summary for grouped analysis
/// </summary>
public class MaterialSummaryDto
{
    public int MaterialID { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
}

/// <summary>
/// Vendor summary with materials for grouped analysis
/// </summary>
public class VendorSummaryDto
{
    public int VendorID { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public decimal TotalQuantity { get; set; }
    public decimal TotalAmount { get; set; }
    public List<MaterialSummaryDto> Materials { get; set; } = new List<MaterialSummaryDto>();
}

/// <summary>
/// Material receipt grouped analysis response DTO
/// </summary>
public class MaterialReceiptGroupedAnalysisResponseDto
{
    /// <summary>
    /// Total amount of all matching records
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Total quantity of all matching records
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// Grouped data by vendor with materials
    /// </summary>
    public List<VendorSummaryDto> Data { get; set; } = new List<VendorSummaryDto>();
}

/// <summary>
/// Material unit summary for quick analysis
/// </summary>
public class MaterialUnitSummaryDto
{
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    public string Unit { get; set; } = string.Empty;
}

/// <summary>
/// Material receipt quick analysis response DTO
/// </summary>
public class MaterialReceiptQuickAnalysisResponseDto
{
    /// <summary>
    /// Total amount of all materials at the site
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Grouped data by material and unit
    /// </summary>
    public List<MaterialUnitSummaryDto> Data { get; set; } = new List<MaterialUnitSummaryDto>();
}
