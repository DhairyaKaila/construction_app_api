-- Remove UnitID column from MST_Material table
-- MySQL Migration Script

USE metromultiprint_enc;

-- Drop the foreign key constraint
ALTER TABLE MST_Material DROP FOREIGN KEY fk_material_unit;

-- Drop the UnitID column
ALTER TABLE MST_Material DROP COLUMN UnitID;

-- Drop the index on UnitID (if it exists)
ALTER TABLE MST_Material DROP INDEX idx_unit_id;
