using ConstructionManagement.Domain.Entities;

namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// ICJ create DTO
/// </summary>
public class CreateICJDto
{
    public DateTime TransactionDate { get; set; }
    public int SiteID { get; set; }
    public int MaterialID { get; set; }
    public TransactionType TransactionType { get; set; }
    public int ReferenceID { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal InwardQuantity { get; set; }
    public decimal OutwardQuantity { get; set; }
    public decimal BalanceQuantity { get; set; }
    public string? Remarks { get; set; }
}

/// <summary>
/// ICJ response DTO
/// </summary>
public class ICJResponseDto
{
    public int ICJID { get; set; }
    public DateTime TransactionDate { get; set; }
    public int SiteID { get; set; }
    public string? SiteName { get; set; }
    public int MaterialID { get; set; }
    public string? MaterialName { get; set; }
    public TransactionType TransactionType { get; set; }
    public int ReferenceID { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public decimal InwardQuantity { get; set; }
    public decimal OutwardQuantity { get; set; }
    public decimal BalanceQuantity { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedDate { get; set; }
}
