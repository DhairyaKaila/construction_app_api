using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Vendor payment operational entity
/// </summary>
public class VendorPayment : BaseEntity
{
    [Key]
    public int PaymentID { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentNumber { get; set; } = string.Empty;

    [Required]
    public DateTime PaymentDate { get; set; }

    [Required]
    public int VendorID { get; set; }

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public PaymentMode PaymentMode { get; set; }

    [MaxLength(50)]
    public string? ReferenceNumber { get; set; }

    [MaxLength(100)]
    public string? BankName { get; set; }

    [MaxLength(100)]
    public string? BranchName { get; set; }

    [MaxLength(20)]
    public string? AccountNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsApproved { get; set; } = false;

    public int? ApprovedByUserID { get; set; }

    public DateTime? ApprovedDate { get; set; }

    // Navigation properties
    public virtual Vendor Vendor { get; set; } = null!;
    public virtual User? ApprovedByUser { get; set; }
    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

/// <summary>
/// Payment mode enumeration
/// </summary>
public enum PaymentMode
{
    Cash,
    Cheque,
    NEFT,
    RTGS,
    UPI
}
