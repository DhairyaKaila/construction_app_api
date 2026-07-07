using ConstructionManagement.Domain.Entities;

namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Vendor payment create DTO
/// </summary>
public class CreateVendorPaymentDto
{
    public string PaymentNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public int VendorID { get; set; }
    public decimal Amount { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? BankName { get; set; }
    public string? BranchName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Remarks { get; set; }
}

/// <summary>
/// Vendor payment update DTO
/// </summary>
public class UpdateVendorPaymentDto
{
    public string PaymentNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public int VendorID { get; set; }
    public decimal Amount { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? BankName { get; set; }
    public string? BranchName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Remarks { get; set; }
    public bool IsApproved { get; set; }
}

/// <summary>
/// Vendor payment response DTO
/// </summary>
public class VendorPaymentResponseDto
{
    public int PaymentID { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public int VendorID { get; set; }
    public string? VendorName { get; set; }
    public decimal Amount { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? BankName { get; set; }
    public string? BranchName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Remarks { get; set; }
    public bool IsApproved { get; set; }
    public int? ApprovedByUserID { get; set; }
    public string? ApprovedByUserName { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}

/// <summary>
/// Approve vendor payment DTO
/// </summary>
public class ApproveVendorPaymentDto
{
    public bool IsApproved { get; set; }
}
