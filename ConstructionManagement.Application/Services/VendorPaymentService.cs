using ConstructionManagement.Application.DTOs;
using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Repositories;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Vendor payment service implementation
/// </summary>
public class VendorPaymentService : IVendorPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public VendorPaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<VendorPaymentResponseDto> GetByIdAsync(int id)
    {
        var payment = await _unitOfWork.VendorPayments.GetByIdAsync(id);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Vendor payment with ID {id} not found");
        }
        return await MapToDtoAsync(payment);
    }

    public async Task<IEnumerable<VendorPaymentResponseDto>> GetAllAsync()
    {
        var payments = await _unitOfWork.VendorPayments.GetAllAsync();
        var result = new List<VendorPaymentResponseDto>();
        foreach (var payment in payments)
        {
            result.Add(await MapToDtoAsync(payment));
        }
        return result;
    }

    public async Task<VendorPaymentResponseDto> CreateAsync(CreateVendorPaymentDto dto)
    {
        if (await _unitOfWork.VendorPayments.ExistsAsync(p => p.PaymentNumber == dto.PaymentNumber))
        {
            throw new InvalidOperationException("Payment number already exists");
        }

        var vendor = await _unitOfWork.Vendors.GetByIdAsync(dto.VendorID);
        if (vendor == null)
        {
            throw new KeyNotFoundException($"Vendor with ID {dto.VendorID} not found");
        }

        var payment = new VendorPayment
        {
            PaymentNumber = dto.PaymentNumber,
            PaymentDate = dto.PaymentDate,
            VendorID = dto.VendorID,
            Amount = dto.Amount,
            PaymentMode = dto.PaymentMode,
            ReferenceNumber = dto.ReferenceNumber,
            BankName = dto.BankName,
            BranchName = dto.BranchName,
            AccountNumber = dto.AccountNumber,
            Remarks = dto.Remarks,
            IsApproved = false,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.VendorPayments.AddAsync(payment);
        return await MapToDtoAsync(payment);
    }

    public async Task<VendorPaymentResponseDto> UpdateAsync(int id, UpdateVendorPaymentDto dto)
    {
        var payment = await _unitOfWork.VendorPayments.GetByIdAsync(id);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Vendor payment with ID {id} not found");
        }

        if (payment.PaymentNumber != dto.PaymentNumber && await _unitOfWork.VendorPayments.ExistsAsync(p => p.PaymentNumber == dto.PaymentNumber))
        {
            throw new InvalidOperationException("Payment number already exists");
        }

        if (payment.IsApproved)
        {
            throw new InvalidOperationException("Cannot update an approved payment");
        }

        payment.PaymentNumber = dto.PaymentNumber;
        payment.PaymentDate = dto.PaymentDate;
        payment.VendorID = dto.VendorID;
        payment.Amount = dto.Amount;
        payment.PaymentMode = dto.PaymentMode;
        payment.ReferenceNumber = dto.ReferenceNumber;
        payment.BankName = dto.BankName;
        payment.BranchName = dto.BranchName;
        payment.AccountNumber = dto.AccountNumber;
        payment.Remarks = dto.Remarks;
        payment.IsApproved = dto.IsApproved;
        payment.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.VendorPayments.UpdateAsync(payment);
        return await MapToDtoAsync(payment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var payment = await _unitOfWork.VendorPayments.GetByIdAsync(id);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Vendor payment with ID {id} not found");
        }

        if (payment.IsApproved)
        {
            throw new InvalidOperationException("Cannot delete an approved payment");
        }

        await _unitOfWork.VendorPayments.DeleteAsync(payment);
        return true;
    }

    public async Task<VendorPaymentResponseDto> ApproveAsync(int id, ApproveVendorPaymentDto dto)
    {
        var payment = await _unitOfWork.VendorPayments.GetByIdAsync(id);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Vendor payment with ID {id} not found");
        }

        if (payment.IsApproved == dto.IsApproved)
        {
            throw new InvalidOperationException($"Payment is already {(dto.IsApproved ? "approved" : "unapproved")}");
        }

        payment.IsApproved = dto.IsApproved;
        payment.ApprovedDate = dto.IsApproved ? DateTime.UtcNow : null;
        payment.ModifiedDate = DateTime.UtcNow;

        await _unitOfWork.VendorPayments.UpdateAsync(payment);
        return await MapToDtoAsync(payment);
    }

    private async Task<VendorPaymentResponseDto> MapToDtoAsync(VendorPayment payment)
    {
        var vendor = await _unitOfWork.Vendors.GetByIdAsync(payment.VendorID);
        var approvedByUser = payment.ApprovedByUserID.HasValue ? await _unitOfWork.Users.GetByIdAsync(payment.ApprovedByUserID.Value) : null;

        return new VendorPaymentResponseDto
        {
            PaymentID = payment.PaymentID,
            PaymentNumber = payment.PaymentNumber,
            PaymentDate = payment.PaymentDate,
            VendorID = payment.VendorID,
            VendorName = vendor?.VendorName,
            Amount = payment.Amount,
            PaymentMode = payment.PaymentMode,
            ReferenceNumber = payment.ReferenceNumber,
            BankName = payment.BankName,
            BranchName = payment.BranchName,
            AccountNumber = payment.AccountNumber,
            Remarks = payment.Remarks,
            IsApproved = payment.IsApproved,
            ApprovedByUserID = payment.ApprovedByUserID,
            ApprovedByUserName = approvedByUser?.FullName,
            ApprovedDate = payment.ApprovedDate,
            CreatedDate = payment.CreatedDate,
            ModifiedDate = payment.ModifiedDate
        };
    }
}
