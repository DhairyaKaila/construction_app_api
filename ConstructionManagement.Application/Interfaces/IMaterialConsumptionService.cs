using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Material consumption service interface
/// </summary>
public interface IMaterialConsumptionService
{
    Task<MaterialConsumptionResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<MaterialConsumptionResponseDto>> GetAllAsync();
    Task<MaterialConsumptionResponseDto> CreateAsync(CreateMaterialConsumptionDto dto);
    Task<MaterialConsumptionResponseDto> UpdateAsync(int id, UpdateMaterialConsumptionDto dto);
    Task<bool> DeleteAsync(int id);
    Task<MaterialConsumptionResponseDto> ApproveAsync(int id, ApproveMaterialConsumptionDto dto);
}
