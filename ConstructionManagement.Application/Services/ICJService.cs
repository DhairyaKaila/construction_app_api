using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// ICJ service implementation
/// </summary>
public class ICJService : IICJService
{
    private readonly IUnitOfWork _unitOfWork;

    public ICJService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ICJResponseDto> GetByIdAsync(int id)
    {
        var icj = await _unitOfWork.ICJEntries.GetByIdAsync(id);
        if (icj == null)
        {
            throw new KeyNotFoundException($"ICJ entry with ID {id} not found");
        }
        return await MapToDtoAsync(icj);
    }

    public async Task<IEnumerable<ICJResponseDto>> GetAllAsync()
    {
        var icjEntries = await _unitOfWork.ICJEntries.GetAllAsync();
        var result = new List<ICJResponseDto>();
        foreach (var icj in icjEntries)
        {
            result.Add(await MapToDtoAsync(icj));
        }
        return result;
    }

    public async Task<IEnumerable<ICJResponseDto>> GetBySiteAsync(int siteId)
    {
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(i => i.SiteID == siteId);
        var result = new List<ICJResponseDto>();
        foreach (var icj in icjEntries)
        {
            result.Add(await MapToDtoAsync(icj));
        }
        return result;
    }

    public async Task<IEnumerable<ICJResponseDto>> GetByMaterialAsync(int materialId)
    {
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(i => i.MaterialID == materialId);
        var result = new List<ICJResponseDto>();
        foreach (var icj in icjEntries)
        {
            result.Add(await MapToDtoAsync(icj));
        }
        return result;
    }

    public async Task<IEnumerable<ICJResponseDto>> GetBySiteAndMaterialAsync(int siteId, int materialId)
    {
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(i => i.SiteID == siteId && i.MaterialID == materialId);
        var result = new List<ICJResponseDto>();
        foreach (var icj in icjEntries)
        {
            result.Add(await MapToDtoAsync(icj));
        }
        return result.OrderBy(i => i.TransactionDate);
    }

    public async Task<decimal> GetCurrentBalanceAsync(int siteId, int materialId)
    {
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(i => i.SiteID == siteId && i.MaterialID == materialId);
        var lastEntry = icjEntries.OrderByDescending(i => i.TransactionDate).ThenByDescending(i => i.ICJID).FirstOrDefault();
        
        if (lastEntry == null)
        {
            return 0;
        }

        return lastEntry.BalanceQuantity;
    }

    private async Task<ICJResponseDto> MapToDtoAsync(ICJ icj)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(icj.SiteID);
        var material = await _unitOfWork.Materials.GetByIdAsync(icj.MaterialID);

        return new ICJResponseDto
        {
            ICJID = icj.ICJID,
            TransactionDate = icj.TransactionDate,
            SiteID = icj.SiteID,
            SiteName = site?.SiteName,
            MaterialID = icj.MaterialID,
            MaterialName = material?.MaterialName,
            TransactionType = icj.TransactionType,
            ReferenceID = icj.ReferenceID,
            ReferenceNumber = icj.ReferenceNumber,
            InwardQuantity = icj.InwardQuantity,
            OutwardQuantity = icj.OutwardQuantity,
            BalanceQuantity = icj.BalanceQuantity,
            Remarks = icj.Remarks,
            CreatedDate = icj.CreatedDate
        };
    }
}
