using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// UserWiseConstructionSite service implementation
/// </summary>
public class UserWiseConstructionSiteService : IUserWiseConstructionSiteService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserWiseConstructionSiteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserWiseConstructionSiteResponseDto> GetByIdAsync(int id)
    {
        var userSite = await _unitOfWork.UserWiseConstructionSites.GetByIdAsync(id);
        if (userSite == null)
        {
            throw new KeyNotFoundException($"User wise construction site with ID {id} not found");
        }
        return await MapToDtoAsync(userSite);
    }

    public async Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetAllAsync()
    {
        var userSites = await _unitOfWork.UserWiseConstructionSites.GetAllAsync();
        var result = new List<UserWiseConstructionSiteResponseDto>();
        foreach (var userSite in userSites)
        {
            result.Add(await MapToDtoAsync(userSite));
        }
        return result;
    }

    public async Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetByUserIdAsync(int userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {userId} not found");
        }

        var userSites = await _unitOfWork.UserWiseConstructionSites.FindAsync(us => us.UserID == userId);
        var result = new List<UserWiseConstructionSiteResponseDto>();
        foreach (var userSite in userSites)
        {
            result.Add(await MapToDtoAsync(userSite));
        }
        return result;
    }

    public async Task<IEnumerable<UserWiseConstructionSiteResponseDto>> GetBySiteIdAsync(int siteId)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(siteId);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {siteId} not found");
        }

        var userSites = await _unitOfWork.UserWiseConstructionSites.FindAsync(us => us.SiteID == siteId);
        var result = new List<UserWiseConstructionSiteResponseDto>();
        foreach (var userSite in userSites)
        {
            result.Add(await MapToDtoAsync(userSite));
        }
        return result;
    }

    public async Task<UserWiseConstructionSiteResponseDto> CreateAsync(CreateUserWiseConstructionSiteDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(dto.UserID);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {dto.UserID} not found");
        }

        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.SiteID);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {dto.SiteID} not found");
        }

        // Check if the combination already exists
        var existing = (await _unitOfWork.UserWiseConstructionSites.FindAsync(us => us.UserID == dto.UserID && us.SiteID == dto.SiteID)).FirstOrDefault();
        if (existing != null)
        {
            throw new InvalidOperationException("User is already assigned to this site");
        }

        var userSite = new UserWiseConstructionSite
        {
            UserID = dto.UserID,
            SiteID = dto.SiteID,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.UserWiseConstructionSites.AddAsync(userSite);
        return await MapToDtoAsync(userSite);
    }

    public async Task<UserWiseConstructionSiteResponseDto> UpdateAsync(int id, UpdateUserWiseConstructionSiteDto dto)
    {
        var userSite = await _unitOfWork.UserWiseConstructionSites.GetByIdAsync(id);
        if (userSite == null)
        {
            throw new KeyNotFoundException($"User wise construction site with ID {id} not found");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(dto.UserID);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {dto.UserID} not found");
        }

        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.SiteID);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {dto.SiteID} not found");
        }

        // Check if the combination already exists (excluding current record)
        var existing = (await _unitOfWork.UserWiseConstructionSites.FindAsync(us => us.UserID == dto.UserID && us.SiteID == dto.SiteID && us.UserSiteID != id)).FirstOrDefault();
        if (existing != null)
        {
            throw new InvalidOperationException("User is already assigned to this site");
        }

        userSite.UserID = dto.UserID;
        userSite.SiteID = dto.SiteID;
        userSite.IsActive = dto.IsActive;
        userSite.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.UserWiseConstructionSites.UpdateAsync(userSite);
        return await MapToDtoAsync(userSite);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var userSite = await _unitOfWork.UserWiseConstructionSites.GetByIdAsync(id);
        if (userSite == null)
        {
            throw new KeyNotFoundException($"User wise construction site with ID {id} not found");
        }

        await _unitOfWork.UserWiseConstructionSites.DeleteAsync(userSite);
        return true;
    }

    private async Task<UserWiseConstructionSiteResponseDto> MapToDtoAsync(UserWiseConstructionSite userSite)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userSite.UserID);
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(userSite.SiteID);

        return new UserWiseConstructionSiteResponseDto
        {
            UserSiteID = userSite.UserSiteID,
            UserID = userSite.UserID,
            Username = user?.Username,
            UserFullName = user?.FullName,
            SiteID = userSite.SiteID,
            SiteName = site?.SiteName,
            SiteCode = site?.SiteCode,
            IsActive = userSite.IsActive,
            CreatedDate = userSite.CreatedDate,
            ModifiedDate = userSite.ModifiedDate
        };
    }
}
