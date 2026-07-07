using ConstructionManagement.Application.DTOs;
namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Work type service interface
/// </summary>
public interface IWorkTypeService
{
    Task<WorkTypeResponseDto> GetByIdAsync(int id, int loggedInUserId);
    Task<IEnumerable<WorkTypeResponseDto>> GetAllAsync(int loggedInUserId);
    Task<WorkTypeResponseDto> CreateAsync(CreateWorkTypeRequest request, int currentUserId);
    Task<WorkTypeResponseDto> UpdateAsync(int id, UpdateWorkTypeDto dto, int currentUserId);
    Task<bool> DeleteAsync(int id);
}
