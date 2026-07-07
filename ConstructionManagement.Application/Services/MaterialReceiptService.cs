using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq.Expressions;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Material receipt service implementation
/// </summary>
public class MaterialReceiptService : IMaterialReceiptService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IICJService _icjService;

    public MaterialReceiptService(IUnitOfWork unitOfWork, IICJService icjService)
    {
        _unitOfWork = unitOfWork;
        _icjService = icjService;
    }

    public async Task<MaterialReceiptResponseDto> GetByIdAsync(int id)
    {
        var receipt = await _unitOfWork.MaterialReceipts.GetByIdAsync(id);
        if (receipt == null)
        {
            throw new KeyNotFoundException($"Material receipt with ID {id} not found");
        }
        return await MapToDtoAsync(receipt);
    }

    public async Task<IEnumerable<MaterialReceiptResponseDto>> GetAllAsync()
    {
        var receipts = await _unitOfWork.MaterialReceipts.GetAllAsync();
        var result = new List<MaterialReceiptResponseDto>();
        foreach (var receipt in receipts)
        {
            result.Add(await MapToDtoAsync(receipt));
        }
        return result;
    }

    public async Task<PaginatedResponse<MaterialReceiptResponseDto>> GetPagedAsync(int pageNumber, int pageSize, int? siteId = null)
    {
        Debug.WriteLine($"[MaterialReceiptService] GetPagedAsync called - pageNumber: {pageNumber}, pageSize: {pageSize}, siteId: {siteId}");

        // Get total records before filtering
        var allReceipts = await _unitOfWork.MaterialReceipts.GetAllAsync();
        var totalRecordsBeforeFilter = allReceipts.Count();
        Debug.WriteLine($"[MaterialReceiptService] Total records before filtering: {totalRecordsBeforeFilter}");

        Expression<Func<MaterialReceipt, bool>>? predicate = null;
        if (siteId.HasValue)
        {
            predicate = x => x.SiteID == siteId.Value;
            var filteredReceipts = await _unitOfWork.MaterialReceipts.FindAsync(predicate);
            var totalRecordsAfterSiteFilter = filteredReceipts.Count();
            Debug.WriteLine($"[MaterialReceiptService] Total records after SiteID filtering: {totalRecordsAfterSiteFilter}");
        }

        var (receipts, totalCount) = await _unitOfWork.MaterialReceipts.GetPagedAsync(
            pageNumber,
            pageSize,
            predicate: predicate,
            orderBy: x => x.ReceiptID,
            ascending: false,
            includes: new Expression<Func<MaterialReceipt, object>>[]
            {
                x => x.ConstructionSite,
                x => x.Vendor,
                x => x.Material,
                x => x.Unit,
                x => x.ApprovedByUser
            });

        Debug.WriteLine($"[MaterialReceiptService] Total records after pagination: {totalCount}");
        Debug.WriteLine($"[MaterialReceiptService] Paged receipts count: {receipts.Count()}");

        var data = new List<MaterialReceiptResponseDto>();
        foreach (var receipt in receipts)
        {
            data.Add(await MapToDtoAsync(receipt));
        }

        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        Debug.WriteLine($"[MaterialReceiptService] Pagination response - pageNumber: {pageNumber}, pageSize: {pageSize}, totalRecords: {totalCount}, totalPages: {totalPages}, data.Count: {data.Count}");

        return new PaginatedResponse<MaterialReceiptResponseDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalCount,
            TotalPages = totalPages,
            Data = data
        };
    }

    public async Task<SearchPagedResponse<MaterialReceiptResponseDto>> SearchAsync(string keyword, int pageNumber, int pageSize, int? siteId = null)
    {
        var query = _unitOfWork.MaterialReceipts.GetQueryable();

        var searchTerm = keyword.ToLower();

        query = query.Where(r =>
            r.ReceiptNumber.ToLower().Contains(searchTerm) ||
            (r.InvoiceNumber != null && r.InvoiceNumber.ToLower().Contains(searchTerm)) ||
            (r.ChallanNumber != null && r.ChallanNumber.ToLower().Contains(searchTerm)) ||
            (r.VehicleNumber != null && r.VehicleNumber.ToLower().Contains(searchTerm)) ||
            (r.Remarks != null && r.Remarks.ToLower().Contains(searchTerm)) ||
            (r.Material != null && r.Material.MaterialName.ToLower().Contains(searchTerm)) ||
            (r.Vendor != null && r.Vendor.VendorName.ToLower().Contains(searchTerm))
        );

        if (siteId.HasValue)
        {
            query = query.Where(r => r.SiteID == siteId.Value);
        }

        var totalRecords = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        var receipts = await query
            .Include(r => r.ConstructionSite)
            .Include(r => r.Vendor)
            .Include(r => r.Material)
            .Include(r => r.Unit)
            .Include(r => r.ApprovedByUser)
            .OrderByDescending(r => r.ReceiptID)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var data = new List<MaterialReceiptResponseDto>();
        foreach (var receipt in receipts)
        {
            data.Add(await MapToDtoAsync(receipt));
        }

        return new SearchPagedResponse<MaterialReceiptResponseDto>
        {
            Keyword = keyword,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = data
        };
    }

    public async Task<MaterialReceiptAnalysisResponseDto> GetAnalysisAsync(int? vendorID, int? materialID, DateTime? startDate, DateTime? endDate, int? siteId)
    {
        var query = _unitOfWork.MaterialReceipts.GetQueryable();

        // Apply filters dynamically
        if (siteId.HasValue)
        {
            query = query.Where(x => x.SiteID == siteId.Value);
        }

        if (vendorID.HasValue)
        {
            query = query.Where(x => x.VendorID == vendorID.Value);
        }

        if (materialID.HasValue)
        {
            query = query.Where(x => x.MaterialID == materialID.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(x => x.ReceiptDate.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.ReceiptDate.Date <= endDate.Value.Date);
        }

        // Calculate summary
        var totalAmount = await query.SumAsync(x => x.Amount) ?? 0;
        var totalQuantity = await query.SumAsync(x => x.Quantity);

        // Get all data with AsNoTracking for performance
        var receipts = await query
            .AsNoTracking()
            .Include(r => r.ConstructionSite)
            .Include(r => r.Vendor)
            .Include(r => r.Material)
            .Include(r => r.Unit)
            .Include(r => r.ApprovedByUser)
            .OrderByDescending(r => r.ReceiptDate)
            .ToListAsync();

        var data = new List<MaterialReceiptResponseDto>();
        foreach (var receipt in receipts)
        {
            data.Add(await MapToDtoAsync(receipt));
        }

        return new MaterialReceiptAnalysisResponseDto
        {
            TotalAmount = totalAmount,
            TotalQuantity = totalQuantity,
            Data = data
        };
    }

    public async Task<MaterialReceiptQuickAnalysisResponseDto> GetQuickAnalysisAsync(int siteId)
    {
        var query = _unitOfWork.MaterialReceipts.GetQueryable();

        // Filter by site
        query = query.Where(x => x.SiteID == siteId);

        // Get all data with includes
        var receipts = await query
            .AsNoTracking()
            .Include(r => r.Material)
            .Include(r => r.Unit)
            .ToListAsync();

        // Calculate total amount
        var totalAmount = receipts.Sum(r => r.Amount ?? 0);

        // Group by material name and unit
        var groupedData = receipts
            .Select(r => new
            {
                MaterialName = r.Material?.MaterialName ?? "Unknown",
                Unit = r.Unit?.UnitName ?? "Unknown",
                Quantity = r.Quantity,
                Amount = r.Amount ?? 0
            })
            .GroupBy(r => new { r.MaterialName, r.Unit })
            .Select(group => new MaterialUnitSummaryDto
            {
                MaterialName = group.Key.MaterialName,
                Quantity = group.Sum(r => r.Quantity),
                Amount = group.Sum(r => r.Amount),
                Unit = group.Key.Unit
            })
            .OrderBy(m => m.MaterialName)
            .ThenBy(m => m.Unit)
            .ToList();

        return new MaterialReceiptQuickAnalysisResponseDto
        {
            TotalAmount = totalAmount,
            Data = groupedData
        };
    }

    public async Task<MaterialReceiptGroupedAnalysisResponseDto> GetGroupedAnalysisAsync(int? vendorID, int? materialID, DateTime? startDate, DateTime? endDate, int? siteId)
    {
        var query = _unitOfWork.MaterialReceipts.GetQueryable();

        // Apply filters dynamically
        if (siteId.HasValue)
        {
            query = query.Where(x => x.SiteID == siteId.Value);
        }

        if (vendorID.HasValue)
        {
            query = query.Where(x => x.VendorID == vendorID.Value);
        }

        if (materialID.HasValue)
        {
            query = query.Where(x => x.MaterialID == materialID.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(x => x.ReceiptDate.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.ReceiptDate.Date <= endDate.Value.Date);
        }

        // Calculate summary
        var totalAmount = await query.SumAsync(x => x.Amount) ?? 0;
        var totalQuantity = await query.SumAsync(x => x.Quantity);

        // Get all data with includes
        var receipts = await query
            .AsNoTracking()
            .Include(r => r.Vendor)
            .Include(r => r.Material)
            .OrderByDescending(r => r.ReceiptDate)
            .ToListAsync();

        // Group by vendor, then by material
        var groupedData = receipts
            .Select(r => new 
            {
                r.VendorID,
                VendorName = r.Vendor?.VendorName ?? "Unknown",
                r.MaterialID,
                MaterialName = r.Material?.MaterialName ?? "Unknown",
                r.Quantity,
                Amount = r.Amount ?? 0
            })
            .GroupBy(r => new { r.VendorID, r.VendorName })
            .Select(vendorGroup => new VendorSummaryDto
            {
                VendorID = vendorGroup.Key.VendorID,
                VendorName = vendorGroup.Key.VendorName,
                TotalQuantity = vendorGroup.Sum(r => r.Quantity),
                TotalAmount = vendorGroup.Sum(r => r.Amount),
                Materials = vendorGroup
                    .GroupBy(r => new { r.MaterialID, r.MaterialName })
                    .Select(materialGroup => new MaterialSummaryDto
                    {
                        MaterialID = materialGroup.Key.MaterialID,
                        MaterialName = materialGroup.Key.MaterialName,
                        Quantity = materialGroup.Sum(r => r.Quantity),
                        Amount = materialGroup.Sum(r => r.Amount)
                    })
                    .OrderBy(m => m.MaterialName)
                    .ToList()
            })
            .OrderBy(v => v.VendorName)
            .ToList();

        return new MaterialReceiptGroupedAnalysisResponseDto
        {
            TotalAmount = totalAmount,
            TotalQuantity = totalQuantity,
            Data = groupedData
        };
    }

    public async Task<MaterialReceiptResponseDto> CreateAsync(CreateMaterialReceiptDto dto)
    {
        if (await _unitOfWork.MaterialReceipts.ExistsAsync(r => r.ReceiptNumber == dto.ReceiptNumber))
        {
            throw new InvalidOperationException("Receipt number already exists");
        }

        var site = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.SiteID);
        if (site == null)
        {
            throw new KeyNotFoundException($"Construction site with ID {dto.SiteID} not found");
        }

        var vendor = await _unitOfWork.Vendors.GetByIdAsync(dto.VendorID);
        if (vendor == null)
        {
            throw new KeyNotFoundException($"Vendor with ID {dto.VendorID} not found");
        }

        var material = await _unitOfWork.Materials.GetByIdAsync(dto.MaterialID);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {dto.MaterialID} not found");
        }

        var unit = await _unitOfWork.Units.GetByIdAsync(dto.UnitID);
        if (unit == null)
        {
            throw new KeyNotFoundException($"Unit with ID {dto.UnitID} not found");
        }

        var receipt = new MaterialReceipt
        {
            ReceiptNumber = dto.ReceiptNumber,
            ReceiptDate = dto.ReceiptDate,
            SiteID = dto.SiteID,
            VendorID = dto.VendorID,
            MaterialID = dto.MaterialID,
            UnitID = dto.UnitID,
            Quantity = dto.Quantity,
            Rate = dto.Rate,
            GST = dto.GST,
            InvoiceNumber = dto.InvoiceNumber,
            InvoiceDate = dto.InvoiceDate,
            ChallanNumber = dto.ChallanNumber,
            ChallanDate = dto.ChallanDate,
            VehicleNumber = dto.VehicleNumber,
            Remarks = dto.Remarks,
            ChallanPhoto = dto.ChallanPhoto,
            IsApproved = false,
            CreatedDate = DateTime.UtcNow,
            CreatedByUserID = dto.CreatedByUserID,
            ModifiedByUserID = dto.ModifiedByUserID
        };

        await _unitOfWork.MaterialReceipts.AddAsync(receipt);
        return await MapToDtoAsync(receipt);
    }

    public async Task<MaterialReceiptResponseDto> UpdateAsync(int id, UpdateMaterialReceiptDto dto)
    {
        var receipt = await _unitOfWork.MaterialReceipts.GetByIdAsync(id);
        if (receipt == null)
        {
            throw new KeyNotFoundException($"Material receipt with ID {id} not found");
        }

        if (receipt.IsApproved)
        {
            throw new InvalidOperationException("Cannot update an approved receipt");
        }

        var unit = await _unitOfWork.Units.GetByIdAsync(dto.UnitID);
        if (unit == null)
        {
            throw new KeyNotFoundException($"Unit with ID {dto.UnitID} not found");
        }

        receipt.ReceiptDate = dto.ReceiptDate;
        receipt.SiteID = dto.SiteID;
        receipt.VendorID = dto.VendorID;
        receipt.MaterialID = dto.MaterialID;
        receipt.UnitID = dto.UnitID;
        receipt.Quantity = dto.Quantity;
        receipt.Rate = dto.Rate;
        receipt.GST = dto.GST;
        receipt.InvoiceNumber = dto.InvoiceNumber;
        receipt.InvoiceDate = dto.InvoiceDate;
        receipt.ChallanNumber = dto.ChallanNumber;
        receipt.ChallanDate = dto.ChallanDate;
        receipt.VehicleNumber = dto.VehicleNumber;
        receipt.Remarks = dto.Remarks;
        receipt.ChallanPhoto = dto.ChallanPhoto;
        receipt.IsApproved = dto.IsApproved;
        receipt.ModifiedDate = DateTime.UtcNow;
        receipt.ModifiedByUserID = dto.ModifiedByUserID;

        await _unitOfWork.MaterialReceipts.UpdateAsync(receipt);
        return await MapToDtoAsync(receipt);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var receipt = await _unitOfWork.MaterialReceipts.GetByIdAsync(id);
        if (receipt == null)
        {
            throw new KeyNotFoundException($"Material receipt with ID {id} not found");
        }

        if (receipt.IsApproved)
        {
            throw new InvalidOperationException("Cannot delete an approved receipt");
        }

        await _unitOfWork.MaterialReceipts.DeleteAsync(receipt);
        return true;
    }

    public async Task<MaterialReceiptResponseDto> ApproveAsync(int id, ApproveMaterialReceiptDto dto)
    {
        var receipt = await _unitOfWork.MaterialReceipts.GetByIdAsync(id);
        if (receipt == null)
        {
            throw new KeyNotFoundException($"Material receipt with ID {id} not found");
        }

        if (receipt.IsApproved == dto.IsApproved)
        {
            throw new InvalidOperationException($"Receipt is already {(dto.IsApproved ? "approved" : "unapproved")}");
        }

        receipt.IsApproved = dto.IsApproved;
        receipt.ApprovedDate = dto.IsApproved ? DateTime.UtcNow : null;
        receipt.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.MaterialReceipts.UpdateAsync(receipt);

        // Create ICJ entry when approved
        if (dto.IsApproved)
        {
            await CreateICJEntryAsync(receipt);
        }

        return await MapToDtoAsync(receipt);
    }

    private async Task CreateICJEntryAsync(MaterialReceipt receipt)
    {
        var currentBalance = await _icjService.GetCurrentBalanceAsync(receipt.SiteID, receipt.MaterialID);
        var newBalance = currentBalance + receipt.Quantity;

        var icj = new ICJ
        {
            TransactionDate = receipt.ReceiptDate,
            SiteID = receipt.SiteID,
            MaterialID = receipt.MaterialID,
            TransactionType = TransactionType.Receipt,
            ReferenceID = receipt.ReceiptID,
            ReferenceNumber = receipt.ReceiptNumber,
            InwardQuantity = receipt.Quantity,
            OutwardQuantity = 0,
            BalanceQuantity = newBalance,
            Remarks = $"Material receipt - {receipt.Remarks}",
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.ICJEntries.AddAsync(icj);
    }

    private async Task<MaterialReceiptResponseDto> MapToDtoAsync(MaterialReceipt receipt)
    {
        Debug.WriteLine($"[MaterialReceiptService] MapToDtoAsync called - ReceiptID: {receipt.ReceiptID}, ReceiptNumber: {receipt.ReceiptNumber}");

        // Use navigation properties if already loaded, otherwise fetch from database
        var site = receipt.ConstructionSite ?? await _unitOfWork.ConstructionSites.GetByIdAsync(receipt.SiteID);
        var vendor = receipt.Vendor ?? await _unitOfWork.Vendors.GetByIdAsync(receipt.VendorID);
        var material = receipt.Material ?? await _unitOfWork.Materials.GetByIdAsync(receipt.MaterialID);
        var unit = receipt.Unit ?? await _unitOfWork.Units.GetByIdAsync(receipt.UnitID);
        var approvedByUser = receipt.ApprovedByUser ?? (receipt.ApprovedByUserID.HasValue ? await _unitOfWork.Users.GetByIdAsync(receipt.ApprovedByUserID.Value) : null);

        Debug.WriteLine($"[MaterialReceiptService] MapToDtoAsync - SiteName: {site?.SiteName}, VendorName: {vendor?.VendorName}, MaterialName: {material?.MaterialName}, Quantity: {receipt.Quantity}, Rate: {receipt.Rate}, Amount: {receipt.Amount}");

        return new MaterialReceiptResponseDto
        {
            ReceiptID = receipt.ReceiptID,
            ReceiptNumber = receipt.ReceiptNumber,
            ReceiptDate = receipt.ReceiptDate,
            SiteID = receipt.SiteID,
            SiteName = site?.SiteName,
            VendorID = receipt.VendorID,
            VendorName = vendor?.VendorName,
            MaterialID = receipt.MaterialID,
            MaterialName = material?.MaterialName,
            UnitID = receipt.UnitID,
            UnitName = unit?.UnitName,
            Quantity = receipt.Quantity,
            Rate = receipt.Rate,
            GST = receipt.GST,
            Amount = receipt.Amount,
            InvoiceNumber = receipt.InvoiceNumber,
            InvoiceDate = receipt.InvoiceDate,
            ChallanNumber = receipt.ChallanNumber,
            ChallanDate = receipt.ChallanDate,
            VehicleNumber = receipt.VehicleNumber,
            Remarks = receipt.Remarks,
            ChallanPhoto = receipt.ChallanPhoto,
            IsApproved = receipt.IsApproved,
            ApprovedByUserID = receipt.ApprovedByUserID,
            ApprovedByUserName = approvedByUser?.FullName,
            ApprovedDate = receipt.ApprovedDate,
            CreatedDate = receipt.CreatedDate,
            ModifiedDate = receipt.ModifiedDate
        };
    }
}
