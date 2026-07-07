using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Vendor master entity
/// </summary>
public class Vendor : BaseEntity
{
    [Key]
    public int VendorID { get; set; }

    [Required]
    [MaxLength(200)]
    public string VendorName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string VendorCode { get; set; } = string.Empty;

    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(10)]
    public string? Pincode { get; set; }

    [MaxLength(15)]
    public string? GSTNumber { get; set; }

    [MaxLength(10)]
    public string? PANNumber { get; set; }

    [MaxLength(100)]
    public string? ContactPerson { get; set; }

    [MaxLength(20)]
    public string? ContactNumber { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<MaterialReceipt> MaterialReceipts { get; set; } = new List<MaterialReceipt>();
    public virtual ICollection<VendorPayment> VendorPayments { get; set; } = new List<VendorPayment>();
}
