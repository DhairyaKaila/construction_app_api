using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// User-wise construction site mapping entity
/// </summary>
public class UserWiseConstructionSite : BaseEntity
{
    [Key]
    public int UserSiteID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int SiteID { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ConstructionSite ConstructionSite { get; set; } = null!;
}
