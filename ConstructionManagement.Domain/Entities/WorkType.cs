using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Work type master entity
/// </summary>
public class WorkType : BaseEntity
{
    [Key]
    public int WorkTypeID { get; set; }

    [Required]
    [MaxLength(200)]
    public string WorkTypeName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string WorkTypeCode { get; set; } = string.Empty;

    public string? Description { get; set; }
    /// <summary>
    /// Indicates whether the work type is active and available for selection.
    /// </summary>

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Audit columns (CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate)
    /// are inherited from BaseEntity.
    /// </summary>

    // Navigation properties
    public virtual ICollection<MaterialConsumption> MaterialConsumptions { get; set; } = new List<MaterialConsumption>();
}
