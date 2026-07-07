namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Material transfer create DTO
/// </summary>
public class CreateMaterialTransferDto
{
    public string TransferNumber { get; set; } = string.Empty;
    public DateTime TransferDate { get; set; }
    public int FromSiteID { get; set; }
    public int ToSiteID { get; set; }
    public int MaterialID { get; set; }
    public decimal Quantity { get; set; }
    public string? Remarks { get; set; }
}

/// <summary>
/// Material transfer update DTO
/// </summary>
public class UpdateMaterialTransferDto
{
    public string TransferNumber { get; set; } = string.Empty;
    public DateTime TransferDate { get; set; }
    public int FromSiteID { get; set; }
    public int ToSiteID { get; set; }
    public int MaterialID { get; set; }
    public decimal Quantity { get; set; }
    public string? Remarks { get; set; }
    public bool IsApproved { get; set; }
}

/// <summary>
/// Material transfer response DTO
/// </summary>
public class MaterialTransferResponseDto
{
    public int TransferID { get; set; }
    public string TransferNumber { get; set; } = string.Empty;
    public DateTime TransferDate { get; set; }
    public int FromSiteID { get; set; }
    public string? FromSiteName { get; set; }
    public int ToSiteID { get; set; }
    public string? ToSiteName { get; set; }
    public int MaterialID { get; set; }
    public string? MaterialName { get; set; }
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
/// Approve material transfer DTO
/// </summary>
public class ApproveMaterialTransferDto
{
    public bool IsApproved { get; set; }
}
