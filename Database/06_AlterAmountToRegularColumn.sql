-- Alter Amount column from computed to regular DECIMAL column
-- This allows Amount to be set manually via API instead of being auto-calculated

-- First, drop the computed column
ALTER TABLE OPE_MaterialReceipt 
DROP COLUMN Amount;

-- Then, add it as a regular DECIMAL column
ALTER TABLE OPE_MaterialReceipt 
ADD COLUMN Amount DECIMAL(18,2) NULL;
