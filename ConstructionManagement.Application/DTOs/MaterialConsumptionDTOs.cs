namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Material consumption create DTO
/// </summary>
public class CreateMaterialConsumptionDto
{
    public string ConsumptionNumber { get; set; } = string.Empty;
    public DateTime ConsumptionDate { get; set; }
    public int SiteID { get; set; }
    public int MaterialID { get; set; }
    public int? WorkTypeID { get; set; }
    public decimal Quantity { get; set; }
    public string? Remarks { get; set; }
}

/// <summary>
/// Material consumption update DTO
/// </summary>
public class UpdateMaterialConsumptionDto
{
    public string ConsumptionNumber { get; set; } = string.Empty;
    public DateTime ConsumptionDate { get; set; }
    public int SiteID { get; set; }
    public int MaterialID { get; set; }
    public int? WorkTypeID { get; set; }
    public decimal Quantity { get; set; }
    public string? Remarks { get; set; }
    public bool IsApproved { get; set; }
}

/// <summary>
/// Material consumption response DTO
/// </summary>
public class MaterialConsumptionResponseDto
{
    public int ConsumptionID { get; set; }
    public string ConsumptionNumber { get; set; } = string.Empty;
    public DateTime ConsumptionDate { get; set; }
    public int SiteID { get; set; }
    public string? SiteName { get; set; }
    public int MaterialID { get; set; }
    public string? MaterialName { get; set; }
    public int? WorkTypeID { get; set; }
    public string? WorkTypeName { get; set; }
    public decimal Quantity { get; set; }
    public string? Remarks { get; set; }
    public bool IsApproved { get; set; }
    public int? ApprovedByUserID { get; set; }
    public string? ApprovedByUserName { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}

/// <summary>
/// Approve material consumption DTO
/// </summary>
public class ApproveMaterialConsumptionDto
{
    public bool IsApproved { get; set; }
}
