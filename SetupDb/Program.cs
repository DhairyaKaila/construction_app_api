using MySql.Data.MySqlClient;

var connectionString = "Server=168.220.237.166;Database=metromultiprint_enc;User=metromultiprint_dhirya;Password=62G5EF?&*)9r[4XS;";

try
{
    Console.WriteLine("=== MATERIAL RECEIPT API AUDIT ===");
    Console.WriteLine("Connecting to MySQL database...");
    
    using (var connection = new MySqlConnection(connectionString))
    {
        await connection.OpenAsync();
        Console.WriteLine("Connected to database 'metromultiprint_enc' successfully\n");
        
        // 1. Check total MaterialReceipt records
        Console.WriteLine("1. CHECKING TOTAL MATERIAL RECEIPT RECORDS");
        var countCommand = new MySqlCommand("SELECT COUNT(*) FROM OPE_MaterialReceipt", connection);
        var totalCount = await countCommand.ExecuteScalarAsync();
        Console.WriteLine($"   Total MaterialReceipt records: {totalCount}\n");
        
        // 2. Get top 10 MaterialReceipt records
        Console.WriteLine("2. TOP 10 MATERIAL RECEIPT RECORDS");
        var top10Command = new MySqlCommand("SELECT ReceiptID, ReceiptNumber, ReceiptDate, SiteID, VendorID, MaterialID, Quantity, Rate, IsApproved FROM OPE_MaterialReceipt ORDER BY ReceiptID DESC LIMIT 10", connection);
        using (var reader = await top10Command.ExecuteReaderAsync())
        {
            Console.WriteLine("   ReceiptID | ReceiptNumber    | ReceiptDate | SiteID | VendorID | MaterialID | Quantity | Rate      | IsApproved");
            Console.WriteLine("   ----------|------------------|-------------|--------|----------|------------|----------|-----------|------------");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"   {reader.GetInt32(0),-9} | {reader.GetString(1),-16} | {reader.GetDateTime(2):yyyy-MM-dd} | {reader.GetInt32(3),-6} | {reader.GetInt32(4),-8} | {reader.GetInt32(5),-10} | {reader.GetDecimal(6),-8} | {reader.GetDecimal(7),-9} | {reader.GetBoolean(8)}");
            }
        }
        Console.WriteLine();
        
        // 3. Check distinct SiteID values
        Console.WriteLine("3. DISTINCT SITEID VALUES IN MATERIAL RECEIPT");
        var siteIdCommand = new MySqlCommand("SELECT DISTINCT SiteID FROM OPE_MaterialReceipt ORDER BY SiteID", connection);
        using (var reader = await siteIdCommand.ExecuteReaderAsync())
        {
            Console.Write("   SiteIDs: ");
            var siteIds = new List<int>();
            while (await reader.ReadAsync())
            {
                siteIds.Add(reader.GetInt32(0));
            }
            Console.WriteLine(string.Join(", ", siteIds));
        }
        Console.WriteLine();
        
        // 4. Check Construction Sites
        Console.WriteLine("4. CONSTRUCTION SITES IN DATABASE");
        var sitesCommand = new MySqlCommand("SELECT SiteID, SiteName, SiteCode FROM MST_ConstructionSite ORDER BY SiteID", connection);
        using (var reader = await sitesCommand.ExecuteReaderAsync())
        {
            Console.WriteLine("   SiteID | SiteName                  | SiteCode");
            Console.WriteLine("   -------|---------------------------|----------");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"   {reader.GetInt32(0),-6} | {reader.GetString(1),-25} | {reader.GetString(2)}");
            }
        }
        Console.WriteLine();
        
        // 5. Check MaterialReceipt count by SiteID
        Console.WriteLine("5. MATERIAL RECEIPT COUNT BY SITEID");
        var countBySiteCommand = new MySqlCommand("SELECT SiteID, COUNT(*) as Count FROM OPE_MaterialReceipt GROUP BY SiteID ORDER BY SiteID", connection);
        using (var reader = await countBySiteCommand.ExecuteReaderAsync())
        {
            Console.WriteLine("   SiteID | Count");
            Console.WriteLine("   -------|-------");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"   {reader.GetInt32(0),-6} | {reader.GetInt32(1),-5}");
            }
        }
        Console.WriteLine();
        
        // 6. Check Vendors
        Console.WriteLine("6. VENDORS IN DATABASE");
        var vendorsCommand = new MySqlCommand("SELECT VendorID, VendorName, VendorCode FROM MST_Vendor ORDER BY VendorID LIMIT 10", connection);
        using (var reader = await vendorsCommand.ExecuteReaderAsync())
        {
            Console.WriteLine("   VendorID | VendorName               | VendorCode");
            Console.WriteLine("   ---------|-------------------------|------------");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"   {reader.GetInt32(0),-8} | {reader.GetString(1),-23} | {reader.GetString(2)}");
            }
        }
        Console.WriteLine();
        
        // 7. Check Materials
        Console.WriteLine("7. MATERIALS IN DATABASE");
        var materialsCommand = new MySqlCommand("SELECT MaterialID, MaterialName, MaterialCode FROM MST_Material ORDER BY MaterialID LIMIT 10", connection);
        using (var reader = await materialsCommand.ExecuteReaderAsync())
        {
            Console.WriteLine("   MaterialID | MaterialName            | MaterialCode");
            Console.WriteLine("   -----------|-------------------------|-------------");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"   {reader.GetInt32(0),-10} | {reader.GetString(1),-23} | {reader.GetString(2)}");
            }
        }
        Console.WriteLine();
        
        // 8. Test query with SiteID filter
        Console.WriteLine("8. TEST QUERY WITH SITEID FILTER (SiteID=1)");
        var filterCommand = new MySqlCommand("SELECT COUNT(*) FROM OPE_MaterialReceipt WHERE SiteID = 1", connection);
        var filteredCount = await filterCommand.ExecuteScalarAsync();
        Console.WriteLine($"   Records with SiteID=1: {filteredCount}\n");
        
        Console.WriteLine("=== AUDIT COMPLETE ===");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
    Environment.Exit(1);
}
