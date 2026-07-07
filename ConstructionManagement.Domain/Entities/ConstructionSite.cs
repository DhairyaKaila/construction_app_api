using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Construction site master entity
/// </summary>
public class ConstructionSite : BaseEntity
{
    [Key]
    public int SiteID { get; set; }

    [Required]
    [MaxLength(200)]
    public string SiteName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string SiteCode { get; set; } = string.Empty;

    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(10)]
    public string? Pincode { get; set; }

    [MaxLength(100)]
    public string? ContactPerson { get; set; }

    [MaxLength(20)]
    public string? ContactNumber { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<UserWiseConstructionSite> UserWiseConstructionSites { get; set; } = new List<UserWiseConstructionSite>();
    public virtual ICollection<MaterialReceipt> MaterialReceipts { get; set; } = new List<MaterialReceipt>();
    public virtual ICollection<MaterialTransfer> FromMaterialTransfers { get; set; } = new List<MaterialTransfer>();
    public virtual ICollection<MaterialTransfer> ToMaterialTransfers { get; set; } = new List<MaterialTransfer>();
    public virtual ICollection<MaterialConsumption> MaterialConsumptions { get; set; } = new List<MaterialConsumption>();
    public virtual ICollection<ICJ> ICJEntries { get; set; } = new List<ICJ>();
}
