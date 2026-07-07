using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Material transfer service implementation
/// </summary>
public class MaterialTransferService : IMaterialTransferService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IICJService _icjService;

    public MaterialTransferService(IUnitOfWork unitOfWork, IICJService icjService)
    {
        _unitOfWork = unitOfWork;
        _icjService = icjService;
    }

    public async Task<MaterialTransferResponseDto> GetByIdAsync(int id)
    {
        var transfer = await _unitOfWork.MaterialTransfers.GetByIdAsync(id);
        if (transfer == null)
        {
            throw new KeyNotFoundException($"Material transfer with ID {id} not found");
        }
        return await MapToDtoAsync(transfer);
    }

    public async Task<IEnumerable<MaterialTransferResponseDto>> GetAllAsync()
    {
        var transfers = await _unitOfWork.MaterialTransfers.GetAllAsync();
        var result = new List<MaterialTransferResponseDto>();
        foreach (var transfer in transfers)
        {
            result.Add(await MapToDtoAsync(transfer));
        }
        return result;
    }

    public async Task<MaterialTransferResponseDto> CreateAsync(CreateMaterialTransferDto dto)
    {
        if (await _unitOfWork.MaterialTransfers.ExistsAsync(t => t.TransferNumber == dto.TransferNumber))
        {
            throw new InvalidOperationException("Transfer number already exists");
        }

        if (dto.FromSiteID == dto.ToSiteID)
        {
            throw new InvalidOperationException("From site and To site cannot be the same");
        }

        var fromSite = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.FromSiteID);
        if (fromSite == null)
        {
            throw new KeyNotFoundException($"From site with ID {dto.FromSiteID} not found");
        }

        var toSite = await _unitOfWork.ConstructionSites.GetByIdAsync(dto.ToSiteID);
        if (toSite == null)
        {
            throw new KeyNotFoundException($"To site with ID {dto.ToSiteID} not found");
        }

        var material = await _unitOfWork.Materials.GetByIdAsync(dto.MaterialID);
        if (material == null)
        {
            throw new KeyNotFoundException($"Material with ID {dto.MaterialID} not found");
        }

        // Check if there's enough stock at from site
        var currentBalance = await _icjService.GetCurrentBalanceAsync(dto.FromSiteID, dto.MaterialID);
        if (currentBalance < dto.Quantity)
        {
            throw new InvalidOperationException($"Insufficient stock at from site. Available: {currentBalance}, Required: {dto.Quantity}");
        }

        var transfer = new MaterialTransfer
        {
            TransferNumber = dto.TransferNumber,
            TransferDate = dto.TransferDate,
            FromSiteID = dto.FromSiteID,
            ToSiteID = dto.ToSiteID,
            MaterialID = dto.MaterialID,
            Quantity = dto.Quantity,
            Remarks = dto.Remarks,
            IsApproved = false,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.MaterialTransfers.AddAsync(transfer);
        return await MapToDtoAsync(transfer);
    }

    public async Task<MaterialTransferResponseDto> UpdateAsync(int id, UpdateMaterialTransferDto dto)
    {
        var transfer = await _unitOfWork.MaterialTransfers.GetByIdAsync(id);
        if (transfer == null)
        {
            throw new KeyNotFoundException($"Material transfer with ID {id} not found");
        }

        if (transfer.TransferNumber != dto.TransferNumber && await _unitOfWork.MaterialTransfers.ExistsAsync(t => t.TransferNumber == dto.TransferNumber))
        {
            throw new InvalidOperationException("Transfer number already exists");
        }

        if (transfer.IsApproved)
        {
            throw new InvalidOperationException("Cannot update an approved transfer");
        }

        if (dto.FromSiteID == dto.ToSiteID)
        {
            throw new InvalidOperationException("From site and To site cannot be the same");
        }

        transfer.TransferNumber = dto.TransferNumber;
        transfer.TransferDate = dto.TransferDate;
        transfer.FromSiteID = dto.FromSiteID;
        transfer.ToSiteID = dto.ToSiteID;
        transfer.MaterialID = dto.MaterialID;
        transfer.Quantity = dto.Quantity;
        transfer.Remarks = dto.Remarks;
        transfer.IsApproved = dto.IsApproved;
        transfer.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.MaterialTransfers.UpdateAsync(transfer);
        return await MapToDtoAsync(transfer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transfer = await _unitOfWork.MaterialTransfers.GetByIdAsync(id);
        if (transfer == null)
        {
            throw new KeyNotFoundException($"Material transfer with ID {id} not found");
        }

        if (transfer.IsApproved)
        {
            throw new InvalidOperationException("Cannot delete an approved transfer");
        }

        await _unitOfWork.MaterialTransfers.DeleteAsync(transfer);
        return true;
    }

    public async Task<MaterialTransferResponseDto> ApproveAsync(int id, ApproveMaterialTransferDto dto)
    {
        var transfer = await _unitOfWork.MaterialTransfers.GetByIdAsync(id);
        if (transfer == null)
        {
            throw new KeyNotFoundException($"Material transfer with ID {id} not found");
        }

        if (transfer.IsApproved == dto.IsApproved)
        {
            throw new InvalidOperationException($"Transfer is already {(dto.IsApproved ? "approved" : "unapproved")}");
        }

        if (dto.IsApproved)
        {
            // Check if there's enough stock at from site
            var currentBalance = await _icjService.GetCurrentBalanceAsync(transfer.FromSiteID, transfer.MaterialID);
            if (currentBalance < transfer.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock at from site. Available: {currentBalance}, Required: {transfer.Quantity}");
            }
        }

        transfer.IsApproved = dto.IsApproved;
        transfer.ApprovedDate = dto.IsApproved ? DateTime.UtcNow : null;
        transfer.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.MaterialTransfers.UpdateAsync(transfer);

        // Create ICJ entries when approved
        if (dto.IsApproved)
        {
            await CreateICJEntriesAsync(transfer);
        }

        return await MapToDtoAsync(transfer);
    }

    private async Task CreateICJEntriesAsync(MaterialTransfer transfer)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Transfer Out entry
            var fromBalance = await _icjService.GetCurrentBalanceAsync(transfer.FromSiteID, transfer.MaterialID);
            var newFromBalance = fromBalance - transfer.Quantity;

            var icjOut = new ICJ
            {
                TransactionDate = transfer.TransferDate,
                SiteID = transfer.FromSiteID,
                MaterialID = transfer.MaterialID,
                TransactionType = TransactionType.TransferOut,
                ReferenceID = transfer.TransferID,
                ReferenceNumber = transfer.TransferNumber,
                InwardQuantity = 0,
                OutwardQuantity = transfer.Quantity,
                BalanceQuantity = newFromBalance,
                Remarks = $"Material transfer out - {transfer.Remarks}",
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.ICJEntries.AddAsync(icjOut);

            // Transfer In entry
            var toBalance = await _icjService.GetCurrentBalanceAsync(transfer.ToSiteID, transfer.MaterialID);
            var newToBalance = toBalance + transfer.Quantity;

            var icjIn = new ICJ
            {
                TransactionDate = transfer.TransferDate,
                SiteID = transfer.ToSiteID,
                MaterialID = transfer.MaterialID,
                TransactionType = TransactionType.TransferIn,
                ReferenceID = transfer.TransferID,
                ReferenceNumber = transfer.TransferNumber,
                InwardQuantity = transfer.Quantity,
                OutwardQuantity = 0,
                BalanceQuantity = newToBalance,
                Remarks = $"Material transfer in - {transfer.Remarks}",
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.ICJEntries.AddAsync(icjIn);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    private async Task<MaterialTransferResponseDto> MapToDtoAsync(MaterialTransfer transfer)
    {
        var fromSite = await _unitOfWork.ConstructionSites.GetByIdAsync(transfer.FromSiteID);
        var toSite = await _unitOfWork.ConstructionSites.GetByIdAsync(transfer.ToSiteID);
        var material = await _unitOfWork.Materials.GetByIdAsync(transfer.MaterialID);
        var approvedByUser = transfer.ApprovedByUserID.HasValue ? await _unitOfWork.Users.GetByIdAsync(transfer.ApprovedByUserID.Value) : null;

        return new MaterialTransferResponseDto
        {
            TransferID = transfer.TransferID,
            TransferNumber = transfer.TransferNumber,
            TransferDate = transfer.TransferDate,
            FromSiteID = transfer.FromSiteID,
            FromSiteName = fromSite?.SiteName,
            ToSiteID = transfer.ToSiteID,
            ToSiteName = toSite?.SiteName,
            MaterialID = transfer.MaterialID,
            MaterialName = material?.MaterialName,
            Quantity = transfer.Quantity,
            Remarks = transfer.Remarks,
            IsApproved = transfer.IsApproved,
            ApprovedByUserID = transfer.ApprovedByUserID,
            ApprovedByUserName = approvedByUser?.FullName,
            ApprovedDate = transfer.ApprovedDate,
            CreatedDate = transfer.CreatedDate,
            ModifiedDate = transfer.ModifiedDate
        };
    }
}
