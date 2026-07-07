using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Unit service implementation
/// </summary>
public class UnitService : IUnitService
{
    private readonly IUnitOfWork _unitOfWork;

    public UnitService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UnitResponseDto> GetByIdAsync(int id, int loggedInUserId)
    {
        var unit = await _unitOfWork.Units.FirstOrDefaultAsync(u =>
            u.UnitID == id && u.CreatedByUserID == loggedInUserId);
        if (unit == null)
        {
            throw new KeyNotFoundException($"Unit with ID {id} not found");
        }
        return MapToDto(unit);
    }

    public async Task<IEnumerable<UnitResponseDto>> GetAllAsync(int loggedInUserId)
    {
        var units = await _unitOfWork.Units.FindAsync(u => u.CreatedByUserID == loggedInUserId);
        return units.Select(MapToDto);
    }

    public async Task<UnitResponseDto> CreateAsync(CreateUnitDto dto)
    {
        var unit = new Unit
        {
            UnitName = dto.UnitName,
            UnitSymbol = dto.UnitSymbol,
            Description = dto.Description,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            CreatedByUserID = dto.CreatedByUserID,
            ModifiedByUserID = dto.ModifiedByUserID
        };

        await _unitOfWork.Units.AddAsync(unit);
        return MapToDto(unit);
    }

    public async Task<UnitResponseDto> UpdateAsync(int id, UpdateUnitDto dto)
    {
        var unit = await _unitOfWork.Units.GetByIdAsync(id);
        if (unit == null)
        {
            throw new KeyNotFoundException($"Unit with ID {id} not found");
        }

        unit.UnitName = dto.UnitName;
        unit.UnitSymbol = dto.UnitSymbol;
        unit.Description = dto.Description;
        unit.IsActive = dto.IsActive;
        unit.ModifiedDate = DateTime.UtcNow;
        unit.ModifiedByUserID = dto.ModifiedByUserID;

        await _unitOfWork.Units.UpdateAsync(unit);
        return MapToDto(unit);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var unit = await _unitOfWork.Units.GetByIdAsync(id);
        if (unit == null)
        {
            throw new KeyNotFoundException($"Unit with ID {id} not found");
        }

        // Delete related data
        // Delete material receipts that use this unit
        var materialReceipts = await _unitOfWork.MaterialReceipts.FindAsync(x => x.UnitID == id);
        foreach (var receipt in materialReceipts)
        {
            await _unitOfWork.MaterialReceipts.DeleteAsync(receipt);
        }

        // Finally delete the unit
        await _unitOfWork.Units.DeleteAsync(unit);
        return true;
    }

    private UnitResponseDto MapToDto(Unit unit)
    {
        return new UnitResponseDto
        {
            UnitID = unit.UnitID,
            UnitName = unit.UnitName,
            UnitSymbol = unit.UnitSymbol,
            Description = unit.Description,
            IsActive = unit.IsActive,
            CreatedDate = unit.CreatedDate,
            ModifiedDate = unit.ModifiedDate,
            CreatedByUserID = unit.CreatedByUserID,
            ModifiedByUserID = unit.ModifiedByUserID
        };
    }
}
