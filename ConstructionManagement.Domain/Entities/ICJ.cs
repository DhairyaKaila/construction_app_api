using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Inward/Consumption/Journal - Stock ledger entity
/// </summary>
public class ICJ
{
    [Key]
    public int ICJID { get; set; }

    [Required]
    public DateTime TransactionDate { get; set; }

    [Required]
    public int SiteID { get; set; }

    [Required]
    public int MaterialID { get; set; }

    [Required]
    public TransactionType TransactionType { get; set; }

    [Required]
    public int ReferenceID { get; set; }

    [Required]
    [MaxLength(50)]
    public string ReferenceNumber { get; set; } = string.Empty;

    public decimal InwardQuantity { get; set; } = 0;

    public decimal OutwardQuantity { get; set; } = 0;

    [Required]
    public decimal BalanceQuantity { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ConstructionSite ConstructionSite { get; set; } = null!;
    public virtual Material Material { get; set; } = null!;
}
