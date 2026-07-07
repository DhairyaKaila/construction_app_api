using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Material transfer operational entity
/// </summary>
public class MaterialTransfer : BaseEntity
{
    [Key]
    public int TransferID { get; set; }

    [Required]
    [MaxLength(50)]
    public string TransferNumber { get; set; } = string.Empty;

    [Required]
    public DateTime TransferDate { get; set; }

    [Required]
    public int FromSiteID { get; set; }

    [Required]
    public int ToSiteID { get; set; }

    [Required]
    public int MaterialID { get; set; }

    [Required]
    public decimal Quantity { get; set; }

    public string? Remarks { get; set; }

    public bool IsApproved { get; set; } = false;

    public int? ApprovedByUserID { get; set; }

    public DateTime? ApprovedDate { get; set; }

    // Navigation properties
    public virtual ConstructionSite FromSite { get; set; } = null!;
    public virtual ConstructionSite ToSite { get; set; } = null!;
    public virtual Material Material { get; set; } = null!;
    public virtual User? ApprovedByUser { get; set; }
    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}
