using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Vendor payment service interface
/// </summary>
public interface IVendorPaymentService
{
    Task<VendorPaymentResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<VendorPaymentResponseDto>> GetAllAsync();
    Task<VendorPaymentResponseDto> CreateAsync(CreateVendorPaymentDto dto);
    Task<VendorPaymentResponseDto> UpdateAsync(int id, UpdateVendorPaymentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<VendorPaymentResponseDto> ApproveAsync(int id, ApproveVendorPaymentDto dto);
}
