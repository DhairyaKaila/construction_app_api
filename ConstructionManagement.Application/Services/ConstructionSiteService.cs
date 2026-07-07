using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Construction site service implementation
/// </summary>
public class ConstructionSiteService : IConstructionSiteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ConstructionSiteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ConstructionSiteResponseDto> GetByIdAsync(int id)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(id);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {id} not found");
        }
        return MapToDto(site);
    }

    public async Task<PagedResponse<ConstructionSiteResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? userId = null)
    {
        var query = _unitOfWork.ConstructionSites.GetQueryable();
        
        if (userId.HasValue)
        {
            query = query.Where(s => s.CreatedByUserID == userId.Value);
        }
        
        var totalRecords = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        
        var sites = await query
            .OrderByDescending(s => s.SiteID)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<ConstructionSiteResponseDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = sites.Select(MapToDto).ToList()
        };
    }

    public async Task<SearchPagedResponse<ConstructionSiteResponseDto>> SearchAsync(string keyword, int pageNumber, int pageSize)
    {
        var query = _unitOfWork.ConstructionSites.GetQueryable();
        
        var searchTerm = keyword.ToLower();
        
        query = query.Where(s =>
            s.SiteName.ToLower().Contains(searchTerm) ||
            s.SiteCode.ToLower().Contains(searchTerm) ||
            (s.Address != null && s.Address.ToLower().Contains(searchTerm)) ||
            (s.City != null && s.City.ToLower().Contains(searchTerm)) ||
            (s.State != null && s.State.ToLower().Contains(searchTerm)) ||
            (s.ContactPerson != null && s.ContactPerson.ToLower().Contains(searchTerm)) ||
            (s.ContactNumber != null && s.ContactNumber.Contains(searchTerm))
        );
        
        var totalRecords = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        
        var sites = await query
            .OrderByDescending(s => s.SiteID)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new SearchPagedResponse<ConstructionSiteResponseDto>
        {
            Keyword = keyword,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = sites.Select(MapToDto).ToList()
        };
    }

    public async Task<IEnumerable<ConstructionSiteSimpleDto>> GetAllSimpleAsync(int? userId = null)
    {
        var query = _unitOfWork.ConstructionSites.GetQueryable();
        
        if (userId.HasValue)
        {
            query = query.Where(s => s.CreatedByUserID == userId.Value);
        }
        
        var sites = await query
            .OrderBy(s => s.SiteName)
            .ToListAsync();

        return sites.Select(s => new ConstructionSiteSimpleDto
        {
            SiteID = s.SiteID,
            SiteName = s.SiteName
        }).ToList();
    }

    public async Task<ConstructionSiteResponseDto> CreateAsync(CreateConstructionSiteDto dto)
    {
        if (await _unitOfWork.ConstructionSites.ExistsAsync(s => s.SiteCode == dto.SiteCode))
        {
            throw new InvalidOperationException("Site code already exists");
        }

        var site = new ConstructionSite
        {
            SiteName = dto.SiteName,
            SiteCode = dto.SiteCode,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            Pincode = dto.Pincode,
            ContactPerson = dto.ContactPerson,
            ContactNumber = dto.ContactNumber,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            CreatedByUserID = dto.CreatedByUserID,
            ModifiedByUserID = dto.ModifiedByUserID
        };

        await _unitOfWork.ConstructionSites.AddAsync(site);
        return MapToDto(site);
    }

    public async Task<ConstructionSiteResponseDto> UpdateAsync(int id, UpdateConstructionSiteDto dto)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(id);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {id} not found");
        }

        if (site.SiteCode != dto.SiteCode && await _unitOfWork.ConstructionSites.ExistsAsync(s => s.SiteCode == dto.SiteCode))
        {
            throw new InvalidOperationException("Site code already exists");
        }

        site.SiteName = dto.SiteName;
        site.SiteCode = dto.SiteCode;
        site.Address = dto.Address;
        site.City = dto.City;
        site.State = dto.State;
        site.Pincode = dto.Pincode;
        site.ContactPerson = dto.ContactPerson;
        site.ContactNumber = dto.ContactNumber;
        site.IsActive = dto.IsActive;
        site.ModifiedDate = DateTime.UtcNow;
        site.ModifiedByUserID = dto.ModifiedByUserID;

        await _unitOfWork.ConstructionSites.UpdateAsync(site);
        return MapToDto(site);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(id);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {id} not found");
        }

        // Delete related data in order
        // 1. Delete ICJ entries
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(x => x.SiteID == id);
        foreach (var icj in icjEntries)
        {
            await _unitOfWork.ICJEntries.DeleteAsync(icj);
        }

        // 2. Delete material receipts
        var materialReceipts = await _unitOfWork.MaterialReceipts.FindAsync(x => x.SiteID == id);
        foreach (var receipt in materialReceipts)
        {
            await _unitOfWork.MaterialReceipts.DeleteAsync(receipt);
        }

        // 3. Delete material transfers (from site)
        var fromTransfers = await _unitOfWork.MaterialTransfers.FindAsync(x => x.FromSiteID == id);
        foreach (var transfer in fromTransfers)
        {
            await _unitOfWork.MaterialTransfers.DeleteAsync(transfer);
        }

        // 4. Delete material transfers (to site)
        var toTransfers = await _unitOfWork.MaterialTransfers.FindAsync(x => x.ToSiteID == id);
        foreach (var transfer in toTransfers)
        {
            await _unitOfWork.MaterialTransfers.DeleteAsync(transfer);
        }

        // 5. Delete material consumptions
        var materialConsumptions = await _unitOfWork.MaterialConsumptions.FindAsync(x => x.SiteID == id);
        foreach (var consumption in materialConsumptions)
        {
            await _unitOfWork.MaterialConsumptions.DeleteAsync(consumption);
        }

        // 6. Delete user wise construction sites
        var userWiseSites = await _unitOfWork.UserWiseConstructionSites.FindAsync(x => x.SiteID == id);
        foreach (var userWiseSite in userWiseSites)
        {
            await _unitOfWork.UserWiseConstructionSites.DeleteAsync(userWiseSite);
        }

        // Finally delete the site
        await _unitOfWork.ConstructionSites.DeleteAsync(site);
        return true;
    }

    private ConstructionSiteResponseDto MapToDto(ConstructionSite site)
    {
        return new ConstructionSiteResponseDto
        {
            SiteID = site.SiteID,
            SiteName = site.SiteName,
            SiteCode = site.SiteCode,
            Address = site.Address,
            City = site.City,
            State = site.State,
            Pincode = site.Pincode,
            ContactPerson = site.ContactPerson,
            ContactNumber = site.ContactNumber,
            IsActive = site.IsActive,
            CreatedDate = site.CreatedDate,
            ModifiedDate = site.ModifiedDate,
            CreatedByUserID = site.CreatedByUserID,
            ModifiedByUserID = site.ModifiedByUserID
        };
    }
}
