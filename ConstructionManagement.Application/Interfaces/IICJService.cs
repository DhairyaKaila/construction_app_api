using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// ICJ service interface
/// </summary>
public interface IICJService
{
    Task<ICJResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<ICJResponseDto>> GetAllAsync();
    Task<IEnumerable<ICJResponseDto>> GetBySiteAsync(int siteId);
    Task<IEnumerable<ICJResponseDto>> GetByMaterialAsync(int materialId);
    Task<IEnumerable<ICJResponseDto>> GetBySiteAndMaterialAsync(int siteId, int materialId);
    Task<decimal> GetCurrentBalanceAsync(int siteId, int materialId);
}
