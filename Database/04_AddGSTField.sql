-- Add GST field to MaterialReceipt table
ALTER TABLE OPE_MaterialReceipt 
ADD COLUMN GST DECIMAL(18, 2) NULL;
