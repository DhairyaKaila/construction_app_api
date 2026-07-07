using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManagement.Application.Services;

/// <summary>
/// Report service implementation
/// </summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<object> GetCurrentStockReportAsync()
    {
        var sites = await _unitOfWork.ConstructionSites.GetAllAsync();
        var materials = await _unitOfWork.Materials.GetAllAsync();

        var report = new List<object>();

        foreach (var site in sites.Where(s => s.IsActive))
        {
            foreach (var material in materials.Where(m => m.IsActive))
            {
                var balance = await _unitOfWork.ICJEntries
                    .FindAsync(i => i.SiteID == site.SiteID && i.MaterialID == material.MaterialID);
                var lastEntry = balance.OrderByDescending(i => i.TransactionDate).ThenByDescending(i => i.ICJID).FirstOrDefault();
                var currentBalance = lastEntry?.BalanceQuantity ?? 0;

                if (currentBalance > 0)
                {
                    report.Add(new
                    {
                        SiteID = site.SiteID,
                        SiteName = site.SiteName,
                        SiteCode = site.SiteCode,
                        MaterialID = material.MaterialID,
                        MaterialName = material.MaterialName,
                        MaterialCode = material.MaterialCode,
                        CurrentBalance = currentBalance
                    });
                }
            }
        }

        return report;
    }

    public async Task<object> GetMaterialLedgerAsync(int? siteId, int? materialId, DateTime? fromDate, DateTime? toDate)
    {
        var icjEntries = await _unitOfWork.ICJEntries.GetAllAsync();

        if (siteId.HasValue)
        {
            icjEntries = icjEntries.Where(i => i.SiteID == siteId.Value);
        }

        if (materialId.HasValue)
        {
            icjEntries = icjEntries.Where(i => i.MaterialID == materialId.Value);
        }

        if (fromDate.HasValue)
        {
            icjEntries = icjEntries.Where(i => i.TransactionDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            icjEntries = icjEntries.Where(i => i.TransactionDate <= toDate.Value);
        }

        var orderedEntries = icjEntries.OrderBy(i => i.TransactionDate).ThenBy(i => i.ICJID).ToList();
        var result = new List<object>();

        foreach (var icj in icjEntries)
        {
            var site = await _unitOfWork.ConstructionSites.GetByIdAsync(icj.SiteID);
            var material = await _unitOfWork.Materials.GetByIdAsync(icj.MaterialID);

            result.Add(new
            {
                ICJID = icj.ICJID,
                TransactionDate = icj.TransactionDate,
                SiteName = site?.SiteName,
                MaterialName = material?.MaterialName,
                TransactionType = icj.TransactionType.ToString(),
                ReferenceNumber = icj.ReferenceNumber,
                InwardQuantity = icj.InwardQuantity,
                OutwardQuantity = icj.OutwardQuantity,
                BalanceQuantity = icj.BalanceQuantity,
                Remarks = icj.Remarks
            });
        }

        return result;
    }

    public async Task<object> GetVendorPaymentReportAsync(int? vendorId, DateTime? fromDate, DateTime? toDate)
    {
        var payments = await _unitOfWork.VendorPayments.GetAllAsync();

        if (vendorId.HasValue)
        {
            payments = payments.Where(p => p.VendorID == vendorId.Value);
        }

        if (fromDate.HasValue)
        {
            payments = payments.Where(p => p.PaymentDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            payments = payments.Where(p => p.PaymentDate <= toDate.Value);
        }

        var orderedPayments = payments.OrderBy(p => p.PaymentDate).ToList();
        var result = new List<object>();

        foreach (var payment in payments)
        {
            var vendor = await _unitOfWork.Vendors.GetByIdAsync(payment.VendorID);

            result.Add(new
            {
                PaymentID = payment.PaymentID,
                PaymentNumber = payment.PaymentNumber,
                PaymentDate = payment.PaymentDate,
                VendorName = vendor?.VendorName,
                VendorCode = vendor?.VendorCode,
                Amount = payment.Amount,
                PaymentMode = payment.PaymentMode.ToString(),
                ReferenceNumber = payment.ReferenceNumber,
                BankName = payment.BankName,
                BranchName = payment.BranchName,
                Remarks = payment.Remarks,
                IsApproved = payment.IsApproved
            });
        }

        return result;
    }

    public async Task<object> GetMaterialConsumptionReportAsync(int? siteId, int? materialId, DateTime? fromDate, DateTime? toDate)
    {
        var consumptions = await _unitOfWork.MaterialConsumptions.GetAllAsync();

        if (siteId.HasValue)
        {
            consumptions = consumptions.Where(c => c.SiteID == siteId.Value);
        }

        if (materialId.HasValue)
        {
            consumptions = consumptions.Where(c => c.MaterialID == materialId.Value);
        }

        if (fromDate.HasValue)
        {
            consumptions = consumptions.Where(c => c.ConsumptionDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            consumptions = consumptions.Where(c => c.ConsumptionDate <= toDate.Value);
        }

        var orderedConsumptions = consumptions.OrderBy(c => c.ConsumptionDate).ToList();
        var result = new List<object>();

        foreach (var consumption in consumptions)
        {
            var site = await _unitOfWork.ConstructionSites.GetByIdAsync(consumption.SiteID);
            var material = await _unitOfWork.Materials.GetByIdAsync(consumption.MaterialID);
            var workType = consumption.WorkTypeID.HasValue ? await _unitOfWork.WorkTypes.GetByIdAsync(consumption.WorkTypeID.Value) : null;

            result.Add(new
            {
                ConsumptionID = consumption.ConsumptionID,
                ConsumptionNumber = consumption.ConsumptionNumber,
                ConsumptionDate = consumption.ConsumptionDate,
                SiteName = site?.SiteName,
                MaterialName = material?.MaterialName,
                WorkTypeName = workType?.WorkTypeName,
                Quantity = consumption.Quantity,
                Remarks = consumption.Remarks,
                IsApproved = consumption.IsApproved
            });
        }

        return result;
    }

    public async Task<object> GetSiteWiseStockReportAsync()
    {
        var sites = await _unitOfWork.ConstructionSites.GetAllAsync();
        var result = new List<object>();

        foreach (var site in sites.Where(s => s.IsActive))
        {
            var materials = await _unitOfWork.Materials.GetAllAsync();
            var siteMaterials = new List<object>();

            foreach (var material in materials.Where(m => m.IsActive))
            {
                var balance = await _unitOfWork.ICJEntries
                    .FindAsync(i => i.SiteID == site.SiteID && i.MaterialID == material.MaterialID);
                var lastEntry = balance.OrderByDescending(i => i.TransactionDate).ThenByDescending(i => i.ICJID).FirstOrDefault();
                var currentBalance = lastEntry?.BalanceQuantity ?? 0;

                if (currentBalance > 0)
                {
                    siteMaterials.Add(new
                    {
                        MaterialID = material.MaterialID,
                        MaterialName = material.MaterialName,
                        MaterialCode = material.MaterialCode,
                        CurrentBalance = currentBalance
                    });
                }
            }

            result.Add(new
            {
                SiteID = site.SiteID,
                SiteName = site.SiteName,
                SiteCode = site.SiteCode,
                Materials = siteMaterials
            });
        }

        return result;
    }
}
