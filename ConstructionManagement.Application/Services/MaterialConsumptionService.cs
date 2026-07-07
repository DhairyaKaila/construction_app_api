using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Material consumption service implementation
/// </summary>
public class MaterialConsumptionService : IMaterialConsumptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IICJService _icjService;

    public MaterialConsumptionService(IUnitOfWork unitOfWork, IICJService icjService)
    {
        _unitOfWork = unitOfWork;
        _icjService = icjService;
    }

    public async Task<MaterialConsumptionResponseDto> GetByIdAsync(int id)
    {
        var consumption = await _unitOfWork.MaterialConsumptions.GetByIdAsync(id);
        if (consumption == null)
        {
            throw new KeyNotFoundException($"Material consumption with ID {id} not found");
        }
        return await MapToDtoAsync(consumption);
    }

    public async Task<IEnumerable<MaterialConsumptionResponseDto>> GetAllAsync()
    {
        var consumptions = await _unitOfWork.MaterialConsumptions.GetAllAsync();
        var result = new List<MaterialConsumptionResponseDto>();
        foreach (var consumption in consumptions)
        {
            result.Add(await MapToDtoAsync(consumption));
        }
        return result;
    }

    public async Task<MaterialConsumptionResponseDto> CreateAsync(CreateMaterialConsumptionDto dto)
    {
        if (await _unitOfWork.MaterialConsumptions.ExistsAsync(c => c.ConsumptionNumber == dto.ConsumptionNumber))
        {
            throw new InvalidOperationException("Consumption number already exists");
        }

        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.SiteID);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {dto.SiteID} not found");
        }

        var material = await _unitOfWork.Materials.GetByIdAsync(dto.MaterialID);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {dto.MaterialID} not found");
        }

        if (dto.WorkTypeID.HasValue)
        {
            var workType = await _unitOfWork.WorkTypes.GetByIdAsync(dto.WorkTypeID.Value);
            if (workType == null)
            {
                throw new KeyNotFoundException($"Work type with ID {dto.WorkTypeID} not found");
            }
        }

        var consumption = new MaterialConsumption
        {
            ConsumptionNumber = dto.ConsumptionNumber,
            ConsumptionDate = dto.ConsumptionDate,
            SiteID = dto.SiteID,
            MaterialID = dto.MaterialID,
            WorkTypeID = dto.WorkTypeID,
            Quantity = dto.Quantity,
            Remarks = dto.Remarks,
            IsApproved = false,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.MaterialConsumptions.AddAsync(consumption);
        return await MapToDtoAsync(consumption);
    }

    public async Task<MaterialConsumptionResponseDto> UpdateAsync(int id, UpdateMaterialConsumptionDto dto)
    {
        var consumption = await _unitOfWork.MaterialConsumptions.GetByIdAsync(id);
        if (consumption == null)
        {
            throw new KeyNotFoundException($"Material consumption with ID {id} not found");
        }

        if (consumption.ConsumptionNumber != dto.ConsumptionNumber && await _unitOfWork.MaterialConsumptions.ExistsAsync(c => c.ConsumptionNumber == dto.ConsumptionNumber))
        {
            throw new InvalidOperationException("Consumption number already exists");
        }

        if (consumption.IsApproved)
        {
            throw new InvalidOperationException("Cannot update an approved consumption");
        }

        consumption.ConsumptionNumber = dto.ConsumptionNumber;
        consumption.ConsumptionDate = dto.ConsumptionDate;
        consumption.SiteID = dto.SiteID;
        consumption.MaterialID = dto.MaterialID;
        consumption.WorkTypeID = dto.WorkTypeID;
        consumption.Quantity = dto.Quantity;
        consumption.Remarks = dto.Remarks;
        consumption.IsApproved = dto.IsApproved;
        consumption.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.MaterialConsumptions.UpdateAsync(consumption);
        return await MapToDtoAsync(consumption);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var consumption = await _unitOfWork.MaterialConsumptions.GetByIdAsync(id);
        if (consumption == null)
        {
            throw new KeyNotFoundException($"Material consumption with ID {id} not found");
        }

        if (consumption.IsApproved)
        {
            throw new InvalidOperationException("Cannot delete an approved consumption");
        }

        await _unitOfWork.MaterialConsumptions.DeleteAsync(consumption);
        return true;
    }

    public async Task<MaterialConsumptionResponseDto> ApproveAsync(int id, ApproveMaterialConsumptionDto dto)
    {
        var consumption = await _unitOfWork.MaterialConsumptions.GetByIdAsync(id);
        if (consumption == null)
        {
            throw new KeyNotFoundException($"Material consumption with ID {id} not found");
        }

        if (consumption.IsApproved == dto.IsApproved)
        {
            throw new InvalidOperationException($"Consumption is already {(dto.IsApproved ? "approved" : "unapproved")}");
        }

        if (dto.IsApproved)
        {
            // Check if there's enough stock
            var currentBalance = await _icjService.GetCurrentBalanceAsync(consumption.SiteID, consumption.MaterialID);
            if (currentBalance < consumption.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock. Available: {currentBalance}, Required: {consumption.Quantity}");
            }
        }

        consumption.IsApproved = dto.IsApproved;
        consumption.ApprovedDate = dto.IsApproved ? DateTime.UtcNow : null;
        consumption.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.MaterialConsumptions.UpdateAsync(consumption);

        // Create ICJ entry when approved
        if (dto.IsApproved)
        {
            await CreateICJEntryAsync(consumption);
        }

        return await MapToDtoAsync(consumption);
    }

    private async Task CreateICJEntryAsync(MaterialConsumption consumption)
    {
        var currentBalance = await _icjService.GetCurrentBalanceAsync(consumption.SiteID, consumption.MaterialID);
        var newBalance = currentBalance - consumption.Quantity;

        var icj = new ICJ
        {
            TransactionDate = consumption.ConsumptionDate,
            SiteID = consumption.SiteID,
            MaterialID = consumption.MaterialID,
            TransactionType = TransactionType.Consumption,
            ReferenceID = consumption.ConsumptionID,
            ReferenceNumber = consumption.ConsumptionNumber,
            InwardQuantity = 0,
            OutwardQuantity = consumption.Quantity,
            BalanceQuantity = newBalance,
            Remarks = $"Material consumption - {consumption.Remarks}",
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.ICJEntries.AddAsync(icj);
    }

    private async Task<MaterialConsumptionResponseDto> MapToDtoAsync(MaterialConsumption consumption)
    {
        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(consumption.SiteID);
        var material = await _unitOfWork.Materials.GetByIdAsync(consumption.MaterialID);
        var workType = consumption.WorkTypeID.HasValue ? await _unitOfWork.WorkTypes.GetByIdAsync(consumption.WorkTypeID.Value) : null;
        var approvedByUser = consumption.ApprovedByUserID.HasValue ? await _unitOfWork.Users.GetByIdAsync(consumption.ApprovedByUserID.Value) : null;

        return new MaterialConsumptionResponseDto
        {
            ConsumptionID = consumption.ConsumptionID,
            ConsumptionNumber = consumption.ConsumptionNumber,
            ConsumptionDate = consumption.ConsumptionDate,
            SiteID = consumption.SiteID,
            SiteName = site?.SiteName,
            MaterialID = consumption.MaterialID,
            MaterialName = material?.MaterialName,
            WorkTypeID = consumption.WorkTypeID,
            WorkTypeName = workType?.WorkTypeName,
            Quantity = consumption.Quantity,
            Remarks = consumption.Remarks,
            IsApproved = consumption.IsApproved,
            ApprovedByUserID = consumption.ApprovedByUserID,
            ApprovedByUserName = approvedByUser?.FullName,
            ApprovedDate = consumption.ApprovedDate,
            CreatedDate = consumption.CreatedDate,
            ModifiedDate = consumption.ModifiedDate
        };
    }
}
