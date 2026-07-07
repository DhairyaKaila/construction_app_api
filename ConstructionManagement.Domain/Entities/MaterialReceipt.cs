using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Material receipt operational entity
/// </summary>
public class MaterialReceipt : BaseEntity
{
    [Key]
    public int ReceiptID { get; set; }

    [Required]
    [MaxLength(50)]
    public string ReceiptNumber { get; set; } = string.Empty;

    [Required]
    public DateTime ReceiptDate { get; set; }

    [Required]
    public int SiteID { get; set; }

    [Required]
    public int VendorID { get; set; }

    [Required]
    public int MaterialID { get; set; }

    [Required]
    public int UnitID { get; set; }

    [Required]
    public decimal Quantity { get; set; }

    [Required]
    public decimal Rate { get; set; }

    public decimal? GST { get; set; }

    public decimal? Amount { get; set; }

    [MaxLength(50)]
    public string? InvoiceNumber { get; set; }

    public DateTime? InvoiceDate { get; set; }

    [MaxLength(50)]
    public string? ChallanNumber { get; set; }

    public DateTime? ChallanDate { get; set; }

    [MaxLength(20)]
    public string? VehicleNumber { get; set; }

    public string? Remarks { get; set; }

    public string? ChallanPhoto { get; set; }

    public bool IsApproved { get; set; } = false;

    public int? ApprovedByUserID { get; set; }

    public DateTime? ApprovedDate { get; set; }

    // Navigation properties
    public virtual ConstructionSite ConstructionSite { get; set; } = null!;
    public virtual Vendor Vendor { get; set; } = null!;
    public virtual Material Material { get; set; } = null!;
    public virtual Unit Unit { get; set; } = null!;
    public virtual User? ApprovedByUser { get; set; }
    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}
