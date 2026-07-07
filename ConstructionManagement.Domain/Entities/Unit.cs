using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Unit of measurement master entity
/// </summary>
public class Unit : BaseEntity
{
    [Key]
    public int UnitID { get; set; }

    [Required]
    [MaxLength(50)]
    public string UnitName { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string UnitSymbol { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
