using ConstructionManagement.Domain.Entities;

namespace ConstructionManagement.Infrastructure.Repositories;

/// <summary>
/// Unit of Work interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Master Tables
    IRepository<User> Users { get; }
    IRepository<ConstructionSite> ConstructionSites { get; }
    IRepository<UserWiseConstructionSite> UserWiseConstructionSites { get; }
    IRepository<Unit> Units { get; }
    IRepository<Material> Materials { get; }
    IRepository<Vendor> Vendors { get; }
    IRepository<WorkType> WorkTypes { get; }

    // Operational Tables
    IRepository<MaterialReceipt> MaterialReceipts { get; }
    IRepository<MaterialTransfer> MaterialTransfers { get; }
    IRepository<MaterialConsumption> MaterialConsumptions { get; }
    IRepository<VendorPayment> VendorPayments { get; }
    IRepository<ICJ> ICJEntries { get; }
    IRepository<Attachment> Attachments { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
