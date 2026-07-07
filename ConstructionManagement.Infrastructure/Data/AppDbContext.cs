using ConstructionManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManagement.Infrastructure.Data;

/// <summary>
/// Application database context
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Master Tables
    public DbSet<User> Users { get; set; }
    public DbSet<ConstructionSite> ConstructionSites { get; set; }
    public DbSet<UserWiseConstructionSite> UserWiseConstructionSites { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<WorkType> WorkTypes { get; set; }

    // Operational Tables
    public DbSet<MaterialReceipt> MaterialReceipts { get; set; }
    public DbSet<MaterialTransfer> MaterialTransfers { get; set; }
    public DbSet<MaterialConsumption> MaterialConsumptions { get; set; }
    public DbSet<VendorPayment> VendorPayments { get; set; }
    public DbSet<ICJ> ICJEntries { get; set; }
    public DbSet<Attachment> Attachments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Configure enum conversions
        modelBuilder.Entity<User>()
            .Property(e => e.Role)
            .HasConversion<string>();

        modelBuilder.Entity<MaterialReceipt>()
            .Property(e => e.IsApproved)
            .HasDefaultValue(false);

        modelBuilder.Entity<MaterialTransfer>()
            .Property(e => e.IsApproved)
            .HasDefaultValue(false);

        modelBuilder.Entity<MaterialConsumption>()
            .Property(e => e.IsApproved)
            .HasDefaultValue(false);

        modelBuilder.Entity<VendorPayment>()
            .Property(e => e.PaymentMode)
            .HasConversion<string>();

        modelBuilder.Entity<VendorPayment>()
            .Property(e => e.IsApproved)
            .HasDefaultValue(false);

        modelBuilder.Entity<ICJ>()
            .Property(e => e.TransactionType)
            .HasConversion<string>();

        modelBuilder.Entity<Attachment>()
            .Property(e => e.EntityType)
            .HasConversion<string>();

        // Configure global query filters for soft delete (if implemented)
        // modelBuilder.Entity<BaseEntity>().HasQueryFilter(e => !e.IsDeleted);
    }
}
