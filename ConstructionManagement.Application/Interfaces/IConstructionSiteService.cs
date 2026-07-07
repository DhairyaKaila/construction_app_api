using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Construction site service interface
/// </summary>
public interface IConstructionSiteService
{
    Task<ConstructionSiteResponseDto> GetByIdAsync(int id);
    Task<PagedResponse<ConstructionSiteResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? userId = null);
    Task<SearchPagedResponse<ConstructionSiteResponseDto>> SearchAsync(string keyword, int pageNumber, int pageSize);
    Task<IEnumerable<ConstructionSiteSimpleDto>> GetAllSimpleAsync(int? userId = null);
    Task<ConstructionSiteResponseDto> CreateAsync(CreateConstructionSiteDto dto);
    Task<ConstructionSiteResponseDto> UpdateAsync(int id, UpdateConstructionSiteDto dto);
    Task<bool> DeleteAsync(int id);
}
