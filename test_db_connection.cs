using Microsoft.EntityFrameworkCore;
using ConstructionManagement.Infrastructure.Data;
using ConstructionManagement.Domain.Entities;

var connectionString = "Server=168.220.237.166;Database=metromultiprint_enc;User=metromultiprint_dhirya;Password=62G5EF?&*)9r[4XS];";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 33)))
    .Options;

using var context = new AppDbContext(options);

try
{
    Console.WriteLine("Testing database connection...");
    await context.Database.CanConnectAsync();
    Console.WriteLine("Database connection successful!");
    
    Console.WriteLine("\n=== CHECKING MATERIAL RECEIPT RECORDS ===");
    
    // Check total count
    var totalCount = await context.MaterialReceipts.CountAsync();
    Console.WriteLine($"Total MaterialReceipt records: {totalCount}");
    
    // Get all records
    var allReceipts = await context.MaterialReceipts
        .OrderByDescending(r => r.ReceiptID)
        .Take(10)
        .ToListAsync();
    
    Console.WriteLine($"\nTop 10 MaterialReceipt records:");
    foreach (var receipt in allReceipts)
    {
        Console.WriteLine($"  ReceiptID: {receipt.ReceiptID}, ReceiptNumber: {receipt.ReceiptNumber}, SiteID: {receipt.SiteID}, Quantity: {receipt.Quantity}, Rate: {receipt.Rate}, IsApproved: {receipt.IsApproved}");
    }
    
    Console.WriteLine("\n=== CHECKING SITEID VALUES ===");
    var siteIds = await context.MaterialReceipts
        .Select(r => r.SiteID)
        .Distinct()
        .ToListAsync();
    
    Console.WriteLine($"Distinct SiteIDs in MaterialReceipt: {string.Join(", ", siteIds)}");
    
    Console.WriteLine("\n=== CHECKING CONSTRUCTION SITES ===");
    var sites = await context.ConstructionSites.ToListAsync();
    Console.WriteLine($"Total ConstructionSites: {sites.Count}");
    foreach (var site in sites)
    {
        Console.WriteLine($"  SiteID: {site.SiteID}, SiteName: {site.SiteName}, SiteCode: {site.SiteCode}");
    }
    
    Console.WriteLine("\n=== CHECKING MATERIAL RECEIPTS BY SITE ===");
    foreach (var siteId in siteIds)
    {
        var count = await context.MaterialReceipts.CountAsync(r => r.SiteID == siteId);
        var site = await context.ConstructionSites.FindAsync(siteId);
        Console.WriteLine($"  SiteID {siteId} ({site?.SiteName ?? "Unknown"}): {count} receipts");
    }
    
    Console.WriteLine("\n=== CHECKING VENDORS ===");
    var vendors = await context.Vendors.ToListAsync();
    Console.WriteLine($"Total Vendors: {vendors.Count}");
    foreach (var vendor in vendors.Take(5))
    {
        Console.WriteLine($"  VendorID: {vendor.VendorID}, VendorName: {vendor.VendorName}");
    }
    
    Console.WriteLine("\n=== CHECKING MATERIALS ===");
    var materials = await context.Materials.ToListAsync();
    Console.WriteLine($"Total Materials: {materials.Count}");
    foreach (var material in materials.Take(5))
    {
        Console.WriteLine($"  MaterialID: {material.MaterialID}, MaterialName: {material.MaterialName}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}
