-- Migration: Alter audit fields from INT to BIGINT
-- Date: 2026-06-15
-- Description: Change CreatedByUserID and ModifiedByUserID columns from INT to BIGINT to support larger user IDs

-- For SQL Server
USE [YourDatabaseName];
GO

-- Check if columns exist and alter them
IF EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'MST_ConstructionSite' 
    AND COLUMN_NAME = 'CreatedByUserID'
)
BEGIN
    ALTER TABLE MST_ConstructionSite
    ALTER COLUMN CreatedByUserID BIGINT NULL;
END
GO

IF EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'MST_ConstructionSite' 
    AND COLUMN_NAME = 'ModifiedByUserID'
)
BEGIN
    ALTER TABLE MST_ConstructionSite
    ALTER COLUMN ModifiedByUserID BIGINT NULL;
END
GO

PRINT 'Migration completed: Audit fields altered to BIGINT';
GO
