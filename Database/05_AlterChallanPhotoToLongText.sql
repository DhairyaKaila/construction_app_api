-- Alter ChallanPhoto column from VARCHAR(500) to LONGTEXT to support large base64 strings
ALTER TABLE OPE_MaterialReceipt 
MODIFY COLUMN ChallanPhoto LONGTEXT NULL;
