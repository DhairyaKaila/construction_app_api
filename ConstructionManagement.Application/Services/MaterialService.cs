using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Material service implementation
/// </summary>
public class MaterialService : IMaterialService
{
    private readonly IUnitOfWork _unitOfWork;

    public MaterialService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MaterialResponseDto> GetByIdAsync(int id, int loggedInUserId)
    {
        var material = await _unitOfWork.Materials.FirstOrDefaultAsync(m =>
            m.MaterialID == id && m.CreatedByUserID == loggedInUserId);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {id} not found");
        }
        return await MapToDtoAsync(material);
    }

    public async Task<IEnumerable<MaterialResponseDto>> GetAllAsync(int loggedInUserId)
    {
        var materials = await _unitOfWork.Materials.FindAsync(m => m.CreatedByUserID == loggedInUserId);
        var result = new List<MaterialResponseDto>();
        foreach (var material in materials)
        {
            result.Add(await MapToDtoAsync(material));
        }
        return result;
    }

    public async Task<MaterialResponseDto> CreateAsync(CreateMaterialDto dto)
    {
        if (await _unitOfWork.Materials.ExistsAsync(m => m.MaterialCode == dto.MaterialCode))
        {
            throw new InvalidOperationException("Material code already exists");
        }

        var material = new Material
        {
            MaterialName = dto.MaterialName,
            MaterialCode = dto.MaterialCode,
            Description = dto.Description,
            Category = dto.Category,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            CreatedByUserID = dto.CreatedByUserID,
            ModifiedByUserID = dto.ModifiedByUserID
        };

        await _unitOfWork.Materials.AddAsync(material);
        return await MapToDtoAsync(material);
    }

    public async Task<MaterialResponseDto> UpdateAsync(int id, UpdateMaterialDto dto)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {id} not found");
        }

        if (material.MaterialCode != dto.MaterialCode && await _unitOfWork.Materials.ExistsAsync(m => m.MaterialCode == dto.MaterialCode))
        {
            throw new InvalidOperationException("Material code already exists");
        }

        material.MaterialName = dto.MaterialName;
        material.MaterialCode = dto.MaterialCode;
        material.Description = dto.Description;
        material.Category = dto.Category;
        material.IsActive = dto.IsActive;
        material.ModifiedDate = DateTime.UtcNow;
        material.ModifiedByUserID = dto.ModifiedByUserID;

        await _unitOfWork.Materials.UpdateAsync(material);
        return await MapToDtoAsync(material);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var material = await _unitOfWork.Materials.GetByIdAsync(id);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {id} not found");
        }

        // Delete related data in order
        // 1. Delete ICJ entries
        var icjEntries = await _unitOfWork.ICJEntries.FindAsync(x => x.MaterialID == id);
        foreach (var icj in icjEntries)
        {
            await _unitOfWork.ICJEntries.DeleteAsync(icj);
        }

        // 2. Delete material receipts
        var materialReceipts = await _unitOfWork.MaterialReceipts.FindAsync(x => x.MaterialID == id);
        foreach (var receipt in materialReceipts)
        {
            await _unitOfWork.MaterialReceipts.DeleteAsync(receipt);
        }

        // 3. Delete material transfers
        var materialTransfers = await _unitOfWork.MaterialTransfers.FindAsync(x => x.MaterialID == id);
        foreach (var transfer in materialTransfers)
        {
            await _unitOfWork.MaterialTransfers.DeleteAsync(transfer);
        }

        // 4. Delete material consumptions
        var materialConsumptions = await _unitOfWork.MaterialConsumptions.FindAsync(x => x.MaterialID == id);
        foreach (var consumption in materialConsumptions)
        {
            await _unitOfWork.MaterialConsumptions.DeleteAsync(consumption);
        }

        // Finally delete the material
        await _unitOfWork.Materials.DeleteAsync(material);
        return true;
    }

    private async Task<MaterialResponseDto> MapToDtoAsync(Material material)
    {
        return new MaterialResponseDto
        {
            MaterialID = material.MaterialID,
            MaterialName = material.MaterialName,
            MaterialCode = material.MaterialCode,
            Description = material.Description,
            Category = material.Category,
            IsActive = material.IsActive,
            CreatedDate = material.CreatedDate,
            ModifiedDate = material.ModifiedDate,
            CreatedByUserID = material.CreatedByUserID,
            ModifiedByUserID = material.ModifiedByUserID
        };
    }
}
