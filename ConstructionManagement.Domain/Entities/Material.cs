using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Material master entity
/// </summary>
public class Material : BaseEntity
{
    [Key]
    public int MaterialID { get; set; }

    [Required]
    [MaxLength(200)]
    public string MaterialName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string MaterialCode { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<MaterialReceipt> MaterialReceipts { get; set; } = new List<MaterialReceipt>();
    public virtual ICollection<MaterialTransfer> MaterialTransfers { get; set; } = new List<MaterialTransfer>();
    public virtual ICollection<MaterialConsumption> MaterialConsumptions { get; set; } = new List<MaterialConsumption>();
    public virtual ICollection<ICJ> ICJEntries { get; set; } = new List<ICJ>();
}
