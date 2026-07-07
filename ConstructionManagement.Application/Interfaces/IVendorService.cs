using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Vendor service interface
/// </summary>
public interface IVendorService
{
    Task<VendorResponseDto> GetByIdAsync(int id, int loggedInUserId);
    Task<IEnumerable<VendorResponseDto>> GetAllAsync(int loggedInUserId);
    Task<VendorResponseDto> CreateAsync(CreateVendorDto dto);
    Task<VendorResponseDto> UpdateAsync(int id, UpdateVendorDto dto);
    Task<bool> DeleteAsync(int id);
}
