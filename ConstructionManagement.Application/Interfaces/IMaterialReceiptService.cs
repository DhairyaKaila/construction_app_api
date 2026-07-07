using ConstructionManagement.Application.DTOs;

namespace ConstructionManagement.Application.Interfaces;

/// <summary>
/// Material receipt service interface
/// </summary>
public interface IMaterialReceiptService
{
    Task<MaterialReceiptResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<MaterialReceiptResponseDto>> GetAllAsync();
    Task<PaginatedResponse<MaterialReceiptResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? siteId = null);
    Task<SearchPagedResponse<MaterialReceiptResponseDto>> SearchAsync(string keyword, int pageNumber, int pageSize, int? siteId = null);
    Task<MaterialReceiptAnalysisResponseDto> GetAnalysisAsync(int? vendorID, int? materialID, DateTime? startDate, DateTime? endDate, int? siteId);
    Task<MaterialReceiptGroupedAnalysisResponseDto> GetGroupedAnalysisAsync(int? vendorID, int? materialID, DateTime? startDate, DateTime? endDate, int? siteId);
    Task<MaterialReceiptQuickAnalysisResponseDto> GetQuickAnalysisAsync(int siteId);
    Task<MaterialReceiptResponseDto> CreateAsync(CreateMaterialReceiptDto dto);
    Task<MaterialReceiptResponseDto> UpdateAsync(int id, UpdateMaterialReceiptDto dto);
    Task<bool> DeleteAsync(int id);
    Task<MaterialReceiptResponseDto> ApproveAsync(int id, ApproveMaterialReceiptDto dto);
}
