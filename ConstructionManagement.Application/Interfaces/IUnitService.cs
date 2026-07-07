using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Unit service interface
/// </summary>
public interface IUnitService
{
    Task<UnitResponseDto> GetByIdAsync(int id, int loggedInUserId);
    Task<IEnumerable<UnitResponseDto>> GetAllAsync(int loggedInUserId);
    Task<UnitResponseDto> CreateAsync(CreateUnitDto dto);
    Task<UnitResponseDto> UpdateAsync(int id, UpdateUnitDto dto);
    Task<bool> DeleteAsync(int id);
}
