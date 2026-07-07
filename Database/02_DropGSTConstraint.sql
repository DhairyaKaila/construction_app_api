-- Drop GST check constraint from MST_Vendor table
-- This removes the database-level GST format validation

ALTER TABLE MST_Vendor
DROP CHECK chk_vendor_gst;
