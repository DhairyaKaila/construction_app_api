-- Add UnitID column to OPE_MaterialReceipt table
-- This script adds the UnitID column, index, and foreign key constraint

USE metromultiprint_enc;

-- Add UnitID column
ALTER TABLE OPE_MaterialReceipt 
ADD COLUMN UnitID INT NOT NULL DEFAULT 1 AFTER MaterialID;

-- Add index on UnitID
CREATE INDEX idx_unit_id ON OPE_MaterialReceipt(UnitID);

-- Add foreign key constraint to MST_Unit
ALTER TABLE OPE_MaterialReceipt
ADD CONSTRAINT fk_receipt_unit FOREIGN KEY (UnitID) REFERENCES MST_Unit(UnitID) ON DELETE RESTRICT ON UPDATE CASCADE;
