using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Interface for UserWiseConstructionSite service
/// </summary>
public interface IUserWiseConstructionSiteService
{
    Task<UserWiseConstructionSiteResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetAllAsync();
    Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetByUserIdAsync(int userId);
    Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetBySiteIdAsync(int siteId);
    Task<UserWiseConstructionSiteResponseDto> CreateAsync(CreateUserWiseConstructionSiteDto dto);
    Task<UserWiseConstructionSiteResponseDto> UpdateAsync(int id, UpdateUserWiseConstructionSiteDto dto);
    Task<bool> DeleteAsync(int id);
}
