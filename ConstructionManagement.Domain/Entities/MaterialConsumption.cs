using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Material consumption operational entity
/// </summary>
public class MaterialConsumption : BaseEntity
{
    [Key]
    public int ConsumptionID { get; set; }

    [Required]
    [MaxLength(50)]
    public string ConsumptionNumber { get; set; } = string.Empty;

    [Required]
    public DateTime ConsumptionDate { get; set; }

    [Required]
    public int SiteID { get; set; }

    [Required]
    public int MaterialID { get; set; }

    public int? WorkTypeID { get; set; }

    [Required]
    public decimal Quantity { get; set; }

    public string? Remarks { get; set; }

    public bool IsApproved { get; set; } = false;

    public int? ApprovedByUserID { get; set; }

    public DateTime? ApprovedDate { get; set; }

    // Navigation properties
    public virtual ConstructionSite ConstructionSite { get; set; } = null!;
    public virtual Material Material { get; set; } = null!;
    public virtual WorkType? WorkType { get; set; }
    public virtual User? ApprovedByUser { get; set; }
    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}
