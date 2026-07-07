using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Material transfer service interface
/// </summary>
public interface IMaterialTransferService
{
    Task<MaterialTransferResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<MaterialTransferResponseDto>> GetAllAsync();
    Task<MaterialTransferResponseDto> CreateAsync(CreateMaterialTransferDto dto);
    Task<MaterialTransferResponseDto> UpdateAsync(int id, UpdateMaterialTransferDto dto);
    Task<bool> DeleteAsync(int id);
    Task<MaterialTransferResponseDto> ApproveAsync(int id, ApproveMaterialTransferDto dto);
}
