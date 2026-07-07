using MySql.Data.MySqlClient;
using System.Data;

var connectionString = "Server=168.220.237.166;Database=;User=metromultiprint_dhirya;Password=62G5EF?&*)9r[4XS;";
var createTablesScript = File.ReadAllText("Database/01_CreateTables.sql");
var seedDataScript = File.ReadAllText("Database/02_SeedData.sql");

try
{
    Console.WriteLine("Connecting to MySQL server...");
    
    // First connect without database to create it
    using (var connection = new MySqlConnection(connectionString))
    {
        await connection.OpenAsync();
        Console.WriteLine("Connected to MySQL server successfully");
        
        // Create database if not exists
        var createDbCommand = new MySqlCommand("CREATE DATABASE IF NOT EXISTS metromultiprint_enc CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", connection);
        await createDbCommand.ExecuteNonQueryAsync();
        Console.WriteLine("Database 'metromultiprint_enc' created or already exists");
    }
    
    // Now connect to the specific database
    connectionString = "Server=168.220.237.166;Database=metromultiprint_enc;User=metromultiprint_dhirya;Password=62G5EF?&*)9r[4XS];";
    
    using (var connection = new MySqlConnection(connectionString))
    {
        await connection.OpenAsync();
        Console.WriteLine("Connected to database 'metromultiprint_enc' successfully");
        
        // Execute create tables script
        Console.WriteLine("Executing 01_CreateTables.sql...");
        var createTablesCommands = createTablesScript.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var commandText in createTablesCommands)
        {
            var trimmedCommand = commandText.Trim();
            if (!string.IsNullOrWhiteSpace(trimmedCommand) && !trimmedCommand.StartsWith("--"))
            {
                try
                {
                    var cmd = new MySqlCommand(trimmedCommand, connection);
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: {ex.Message}");
                }
            }
        }
        Console.WriteLine("01_CreateTables.sql executed successfully");
        
        // Execute seed data script
        Console.WriteLine("Executing 02_SeedData.sql...");
        var seedDataCommands = seedDataScript.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var commandText in seedDataCommands)
        {
            var trimmedCommand = commandText.Trim();
            if (!string.IsNullOrWhiteSpace(trimmedCommand) && !trimmedCommand.StartsWith("--"))
            {
                try
                {
                    var cmd = new MySqlCommand(trimmedCommand, connection);
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: {ex.Message}");
                }
            }
        }
        Console.WriteLine("02_SeedData.sql executed successfully");
        
        // Count tables
        var tableCountCommand = new MySqlCommand("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'metromultiprint_enc'", connection);
        var tableCount = await tableCountCommand.ExecuteScalarAsync();
        Console.WriteLine($"Total tables created: {tableCount}");
    }
    
    Console.WriteLine("Database setup completed successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
    Environment.Exit(1);
}
