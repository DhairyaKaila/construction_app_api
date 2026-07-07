using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Material service interface
/// </summary>
public interface IMaterialService
{
    Task<MaterialResponseDto> GetByIdAsync(int id, int loggedInUserId);
    Task<IEnumerable<MaterialResponseDto>> GetAllAsync(int loggedInUserId);
    Task<MaterialResponseDto> CreateAsync(CreateMaterialDto dto);
    Task<MaterialResponseDto> UpdateAsync(int id, UpdateMaterialDto dto);
    Task<bool> DeleteAsync(int id);
}
