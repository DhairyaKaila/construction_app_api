using ConstructionManagement.Domain.Entities;
using ConstructionManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ConstructionManagement.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementation
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    // Master Tables
    private IRepository<User>? _users;
    private IRepository<ConstructionSite>? _constructionSites;
    private IRepository<UserWiseConstructionSite>? _userWiseConstructionSites;
    private IRepository<Unit>? _units;
    private IRepository<Material>? _materials;
    private IRepository<Vendor>? _vendors;
    private IRepository<WorkType>? _workTypes;

    // Operational Tables
    private IRepository<MaterialReceipt>? _materialReceipts;
    private IRepository<MaterialTransfer>? _materialTransfers;
    private IRepository<MaterialConsumption>? _materialConsumptions;
    private IRepository<VendorPayment>? _vendorPayments;
    private IRepository<ICJ>? _icjEntries;
    private IRepository<Attachment>? _attachments;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    // Master Tables
    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<ConstructionSite> ConstructionSites => _constructionSites ??= new Repository<ConstructionSite>(_context);
    public IRepository<UserWiseConstructionSite> UserWiseConstructionSites => _userWiseConstructionSites ??= new Repository<UserWiseConstructionSite>(_context);
    public IRepository<Unit> Units => _units ??= new Repository<Unit>(_context);
    public IRepository<Material> Materials => _materials ??= new Repository<Material>(_context);
    public IRepository<Vendor> Vendors => _vendors ??= new Repository<Vendor>(_context);
    public IRepository<WorkType> WorkTypes => _workTypes ??= new Repository<WorkType>(_context);

    // Operational Tables
    public IRepository<MaterialReceipt> MaterialReceipts => _materialReceipts ??= new Repository<MaterialReceipt>(_context);
    public IRepository<MaterialTransfer> MaterialTransfers => _materialTransfers ??= new Repository<MaterialTransfer>(_context);
    public IRepository<MaterialConsumption> MaterialConsumptions => _materialConsumptions ??= new Repository<MaterialConsumption>(_context);
    public IRepository<VendorPayment> VendorPayments => _vendorPayments ??= new Repository<VendorPayment>(_context);
    public IRepository<ICJ> ICJEntries => _icjEntries ??= new Repository<ICJ>(_context);
    public IRepository<Attachment> Attachments => _attachments ??= new Repository<Attachment>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
