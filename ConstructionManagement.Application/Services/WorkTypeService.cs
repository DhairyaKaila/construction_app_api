using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Work type service implementation
/// </summary>
public class WorkTypeService : IWorkTypeService
{
    private readonly IUnitOfWork _unitOfWork;

    public WorkTypeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<WorkTypeResponseDto> GetByIdAsync(int id, int loggedInUserId)
    {
        var workType = await _unitOfWork.WorkTypes.FirstOrDefaultAsync(w =>
            w.WorkTypeID == id && w.CreatedByUserID == loggedInUserId);
        if (workType == null)
        {
            throw new KeyNotFoundException($"Work type with ID {id} not found");
        }
        return MapToDto(workType);
    }

    public async Task<IEnumerable<WorkTypeResponseDto>> GetAllAsync(int loggedInUserId)
    {
        var workTypes = await _unitOfWork.WorkTypes.FindAsync(w => w.CreatedByUserID == loggedInUserId);
        return workTypes.Select(MapToDto);
    }

    public async Task<WorkTypeResponseDto> CreateAsync(CreateWorkTypeRequest request, int currentUserId)
    {
        var normalizedWorkTypeName = request.WorkTypeName.Trim();
        var normalizedWorkTypeCode = request.WorkTypeCode.Trim();

        if (await _unitOfWork.WorkTypes.ExistsAsync(w => w.WorkTypeCode == normalizedWorkTypeCode))
        {
            throw new InvalidOperationException("Work type code already exists");
        }

        var utcNow = DateTime.UtcNow;

        var workType = new WorkType
        {
            WorkTypeName = normalizedWorkTypeName,
            WorkTypeCode = normalizedWorkTypeCode,
            Description = request.Description?.Trim(),
            IsActive = request.IsActive,
            CreatedByUserID = currentUserId,
            ModifiedByUserID = currentUserId,
            CreatedDate = utcNow,
            ModifiedDate = utcNow
        };

        await _unitOfWork.WorkTypes.AddAsync(workType);
        return MapToDto(workType);
    }

    public async Task<WorkTypeResponseDto> UpdateAsync(int id, UpdateWorkTypeDto dto, int currentUserId)
    {
        var workType = await _unitOfWork.WorkTypes.GetByIdAsync(id);
        if (workType == null)
        {
            throw new KeyNotFoundException($"Work type with ID {id} not found");
        }

        if (workType.WorkTypeCode != dto.WorkTypeCode && await _unitOfWork.WorkTypes.ExistsAsync(w => w.WorkTypeCode == dto.WorkTypeCode))
        {
            throw new InvalidOperationException("Work type code already exists");
        }

        workType.WorkTypeName = dto.WorkTypeName;
        workType.WorkTypeCode = dto.WorkTypeCode;
        workType.Description = dto.Description;
        workType.IsActive = dto.IsActive;
        workType.ModifiedDate = DateTime.UtcNow;
        workType.ModifiedByUserID = currentUserId;

        await _unitOfWork.WorkTypes.UpdateAsync(workType);
        return MapToDto(workType);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var workType = await _unitOfWork.WorkTypes.GetByIdAsync(id);
        if (workType == null)
        {
            throw new KeyNotFoundException($"Work type with ID {id} not found");
        }

        // Delete related data
        // Delete material consumptions that use this work type
        var materialConsumptions = await _unitOfWork.MaterialConsumptions.FindAsync(x => x.WorkTypeID == id);
        foreach (var consumption in materialConsumptions)
        {
            await _unitOfWork.MaterialConsumptions.DeleteAsync(consumption);
        }

        // Finally delete the work type
        await _unitOfWork.WorkTypes.DeleteAsync(workType);
        return true;
    }

    private WorkTypeResponseDto MapToDto(WorkType workType)
    {
        return new WorkTypeResponseDto
        {
            WorkTypeID = workType.WorkTypeID,
            WorkTypeName = workType.WorkTypeName,
            WorkTypeCode = workType.WorkTypeCode,
            Description = workType.Description,
            IsActive = workType.IsActive,
            CreatedDate = workType.CreatedDate,
            ModifiedDate = workType.ModifiedDate,
            CreatedByUserID = workType.CreatedByUserID,
            ModifiedByUserID = workType.ModifiedByUserID
        };
    }
}
