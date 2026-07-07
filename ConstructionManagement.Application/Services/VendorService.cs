using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Vendor service implementation
/// </summary>
public class VendorService : IVendorService
{
    private readonly IUnitOfWork _unitOfWork;

    public VendorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VendorResponseDto> GetByIdAsync(int id, int loggedInUserId)
    {
        var vendor = await _unitOfWork.Vendors.FirstOrDefaultAsync(v =>
            v.VendorID == id && v.CreatedByUserID == loggedInUserId);
        if (vendor == null)
        {
            throw new KeyNotFoundException($"Vendor with ID {id} not found");
        }
        return MapToDto(vendor);
    }

    public async Task<IEnumerable<VendorResponseDto>> GetAllAsync(int loggedInUserId)
    {
        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.CreatedByUserID == loggedInUserId);
        return vendors.Select(MapToDto);
    }

    public async Task<VendorResponseDto> CreateAsync(CreateVendorDto dto)
    {
        if (await _unitOfWork.Vendors.ExistsAsync(v => v.VendorCode == dto.VendorCode))
        {
            throw new InvalidOperationException("Vendor code already exists");
        }

        if (!string.IsNullOrEmpty(dto.GSTNumber) && await _unitOfWork.Vendors.ExistsAsync(v => v.GSTNumber == dto.GSTNumber))
        {
            throw new InvalidOperationException("GST number already exists");
        }

        var vendor = new Vendor
        {
            VendorName = dto.VendorName,
            VendorCode = dto.VendorCode,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            Pincode = dto.Pincode,
            GSTNumber = dto.GSTNumber,
            PANNumber = dto.PANNumber,
            ContactPerson = dto.ContactPerson,
            ContactNumber = dto.ContactNumber,
            Email = dto.Email,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            CreatedByUserID = dto.CreatedByUserID,
            ModifiedByUserID = dto.ModifiedByUserID
        };

        await _unitOfWork.Vendors.AddAsync(vendor);

        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Database error: {ex.Message}. Inner: {ex.InnerException?.Message}. Stack: {ex.StackTrace}",
                ex
            );
        }

        return MapToDto(vendor);
    }

    public async Task<VendorResponseDto> UpdateAsync(int id, UpdateVendorDto dto)
    {
        var vendor = await _unitOfWork.Vendors.GetByIdAsync(id);
        if (vendor == null)
        {
            throw new KeyNotFoundException($"Vendor with ID {id} not found");
        }

        if (vendor.VendorCode != dto.VendorCode && await _unitOfWork.Vendors.ExistsAsync(v => v.VendorCode == dto.VendorCode))
        {
            throw new InvalidOperationException("Vendor code already exists");
        }

        if (!string.IsNullOrEmpty(dto.GSTNumber) && vendor.GSTNumber != dto.GSTNumber && await _unitOfWork.Vendors.ExistsAsync(v => v.GSTNumber == dto.GSTNumber))
        {
            throw new InvalidOperationException("GST number already exists");
        }

        vendor.VendorName = dto.VendorName;
        vendor.VendorCode = dto.VendorCode;
        vendor.Address = dto.Address;
        vendor.City = dto.City;
        vendor.State = dto.State;
        vendor.Pincode = dto.Pincode;
        vendor.GSTNumber = dto.GSTNumber;
        vendor.PANNumber = dto.PANNumber;
        vendor.ContactPerson = dto.ContactPerson;
        vendor.ContactNumber = dto.ContactNumber;
        vendor.Email = dto.Email;
        vendor.IsActive = dto.IsActive;
        vendor.ModifiedDate = DateTime.UtcNow;
        vendor.ModifiedByUserID = dto.ModifiedByUserID;

        await _unitOfWork.Vendors.UpdateAsync(vendor);
        return MapToDto(vendor);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vendor = await _unitOfWork.Vendors.GetByIdAsync(id);
        if (vendor == null)
        {
            throw new KeyNotFoundException($"Vendor with ID {id} not found");
        }

        // Delete related data in order
        // 1. Delete vendor payments
        var vendorPayments = await _unitOfWork.VendorPayments.FindAsync(x => x.VendorID == id);
        foreach (var payment in vendorPayments)
        {
            await _unitOfWork.VendorPayments.DeleteAsync(payment);
        }

        // 2. Delete material receipts
        var materialReceipts = await _unitOfWork.MaterialReceipts.FindAsync(x => x.VendorID == id);
        foreach (var receipt in materialReceipts)
        {
            await _unitOfWork.MaterialReceipts.DeleteAsync(receipt);
        }

        // Finally delete the vendor
        await _unitOfWork.Vendors.DeleteAsync(vendor);
        return true;
    }

    private VendorResponseDto MapToDto(Vendor vendor)
    {
        return new VendorResponseDto
        {
            VendorID = vendor.VendorID,
            VendorName = vendor.VendorName,
            VendorCode = vendor.VendorCode,
            Address = vendor.Address,
            City = vendor.City,
            State = vendor.State,
            Pincode = vendor.Pincode,
            GSTNumber = vendor.GSTNumber,
            PANNumber = vendor.PANNumber,
            ContactPerson = vendor.ContactPerson,
            ContactNumber = vendor.ContactNumber,
            Email = vendor.Email,
            IsActive = vendor.IsActive,
            CreatedDate = vendor.CreatedDate,
            ModifiedDate = vendor.ModifiedDate,
            CreatedByUserID = vendor.CreatedByUserID,
            ModifiedByUserID = vendor.ModifiedByUserID
        };
    }
}
