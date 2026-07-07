using System.ComponentModel.DataAnnotations;

namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// User entity for authentication and authorization
/// </summary>
public class User : BaseEntity
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<UserWiseConstructionSite> UserWiseConstructionSites { get; set; } = new List<UserWiseConstructionSite>();
    public virtual ICollection<MaterialReceipt> ApprovedMaterialReceipts { get; set; } = new List<MaterialReceipt>();
    public virtual ICollection<MaterialTransfer> ApprovedMaterialTransfers { get; set; } = new List<MaterialTransfer>();
    public virtual ICollection<MaterialConsumption> ApprovedMaterialConsumptions { get; set; } = new List<MaterialConsumption>();
    public virtual ICollection<VendorPayment> ApprovedVendorPayments { get; set; } = new List<VendorPayment>();
    public virtual ICollection<Attachment> UploadedAttachments { get; set; } = new List<Attachment>();
}
