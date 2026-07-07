-- Construction Material Management System Seed Data
-- MySQL Seed Data Script

USE metromultiprint_enc;

-- =============================================
-- SEED DATA FOR MASTER TABLES
-- =============================================

-- Seed Units
INSERT INTO MST_Unit (UnitName, UnitSymbol, Description, CreatedByUserID) VALUES
('Piece', 'PCS', 'Individual piece', NULL),
('Kilogram', 'KG', 'Weight in kilograms', NULL),
('Meter', 'MTR', 'Length in meters', NULL),
('Square Meter', 'SQM', 'Area in square meters', NULL),
('Cubic Meter', 'CUM', 'Volume in cubic meters', NULL),
('Liter', 'LTR', 'Volume in liters', NULL),
('Ton', 'TON', 'Weight in tons', NULL),
('Bag', 'BAG', 'Packaged in bags', NULL),
('Bundle', 'BND', 'Packaged in bundles', NULL),
('Set', 'SET', 'Complete set', NULL)
ON DUPLICATE KEY UPDATE UnitName=VALUES(UnitName);

-- Seed Work Types
INSERT INTO MST_WorkTypes (WorkTypeName, WorkTypeCode, Description, CreatedByUserID) VALUES
('Foundation Work', 'WF-001', 'Building foundation construction', NULL),
('Structural Work', 'WS-001', 'Structural framework construction', NULL),
('Brick Work', 'WB-001', 'Brick masonry work', NULL),
('Plastering Work', 'WP-001', 'Wall and ceiling plastering', NULL),
(' Flooring Work', 'WFL-001', 'Floor installation work', NULL),
('Electrical Work', 'WE-001', 'Electrical installation work', NULL),
('Plumbing Work', 'WPL-001', 'Plumbing installation work', NULL),
('Painting Work', 'WPA-001', 'Interior and exterior painting', NULL),
('Carpentry Work', 'WC-001', 'Woodwork and carpentry', NULL),
('Roofing Work', 'WR-001', 'Roof installation and repair', NULL)
ON DUPLICATE KEY UPDATE WorkTypeName=VALUES(WorkTypeName);

-- Seed Materials
INSERT INTO MST_Material (MaterialName, MaterialCode, Description, UnitID, Category, CreatedByUserID) VALUES
('Cement', 'MAT-001', 'Portland cement for construction', 8, 'Construction Material', NULL),
('Steel Rods', 'MAT-002', 'Steel reinforcement bars', 9, 'Construction Material', NULL),
('Sand', 'MAT-003', 'River sand for construction', 2, 'Construction Material', NULL),
('Aggregate', 'MAT-004', 'Stone aggregate for concrete', 2, 'Construction Material', NULL),
('Bricks', 'MAT-005', 'Clay bricks for masonry', 1, 'Construction Material', NULL),
('Paint', 'MAT-006', 'Interior and exterior paint', 8, 'Finishing Material', NULL),
('PVC Pipes', 'MAT-007', 'PVC pipes for plumbing', 3, 'Plumbing Material', NULL),
('Electrical Wires', 'MAT-008', 'Copper electrical wires', 3, 'Electrical Material', NULL),
('Wood', 'MAT-009', 'Timber for carpentry', 2, 'Carpentry Material', NULL),
('Tiles', 'MAT-010', 'Ceramic floor tiles', 1, 'Finishing Material', NULL)
ON DUPLICATE KEY UPDATE MaterialName=VALUES(MaterialName);

-- Seed Construction Sites
INSERT INTO MST_ConstructionSite (SiteName, SiteCode, Address, City, State, Pincode, ContactPerson, ContactNumber, CreatedByUserID) VALUES
('Downtown Commercial Complex', 'SITE-001', '123 Main Street, Downtown', 'Mumbai', 'Maharashtra', '400001', 'Rajesh Kumar', '9876543210', NULL),
('Residential Tower A', 'SITE-002', '456 Palm Avenue, Suburbs', 'Mumbai', 'Maharashtra', '400051', 'Amit Shah', '9876543211', NULL),
('Industrial Warehouse', 'SITE-003', '789 Industrial Area, MIDC', 'Pune', 'Maharashtra', '411019', 'Suresh Patel', '9876543212', NULL),
('Shopping Mall Project', 'SITE-004', '321 Mall Road, City Center', 'Delhi', 'Delhi', '110001', 'Vikram Singh', '9876543213', NULL),
('School Building', 'SITE-005', '654 Education Lane', 'Bangalore', 'Karnataka', '560001', 'Priya Sharma', '9876543214', NULL)
ON DUPLICATE KEY UPDATE SiteName=VALUES(SiteName);

-- Seed Vendors
INSERT INTO MST_Vendor (VendorName, VendorCode, Address, City, State, Pincode, GSTNumber, PANNumber, ContactPerson, ContactNumber, Email, CreatedByUserID) VALUES
('ABC Construction Supplies', 'VEN-001', '100 Supplier Street, Industrial Area', 'Mumbai', 'Maharashtra', '400050', '27AABCU9603R1ZM', 'AABCU9603R', 'Ramesh Gupta', '9123456780', 'ramesh@abc.com', NULL),
('XYZ Steel Traders', 'VEN-002', '200 Steel Market, Trade Zone', 'Pune', 'Maharashtra', '411020', '27BABCX1234R1ZN', 'BABCX1234R', 'Sanjay Mehta', '9123456781', 'sanjay@xyz.com', NULL),
('Global Cement Corp', 'VEN-003', '300 Cement Road, Factory Area', 'Nagpur', 'Maharashtra', '440010', '27CABCG5678R1ZL', 'CABCG5678R', 'Deepak Joshi', '9123456782', 'deepak@global.com', NULL),
('Prime Hardware Store', 'VEN-004', '400 Hardware Lane, Market', 'Delhi', 'Delhi', '110020', '07DABPH9012R1ZT', 'DABPH9012R', 'Anil Verma', '9123456783', 'anil@prime.com', NULL),
('Quality Paints Ltd', 'VEN-005', '500 Paint Avenue, Industrial', 'Bangalore', 'Karnataka', '560030', '29EABQP3456R1ZK', 'EABQP3456R', 'Kavita Nair', '9123456784', 'kavita@quality.com', NULL)
ON DUPLICATE KEY UPDATE VendorName=VALUES(VendorName);

-- Seed Users (Password: Admin@123, Supervisor@123, Accountant@123)
-- Note: These passwords need to be hashed in the application using BCrypt
INSERT INTO SEC_User (Username, PasswordHash, FullName, Email, Mobile, Role, IsActive, CreatedByUserID) VALUES
('admin', '$2a$11$8K1p/a0dL4fG1J1qZ1qZ1O1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ', 'System Administrator', 'admin@construction.com', '9876543215', 'Admin', 1, NULL),
('supervisor1', '$2a$11$8K1p/a0dL4fG1J1qZ1qZ1O1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ', 'Ramesh Supervisor', 'supervisor1@construction.com', '9876543216', 'SiteSupervisor', 1, NULL),
('supervisor2', '$2a$11$8K1p/a0dL4fG1J1qZ1qZ1O1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ', 'Suresh Supervisor', 'supervisor2@construction.com', '9876543217', 'SiteSupervisor', 1, NULL),
('accountant1', '$2a$11$8K1p/a0dL4fG1J1qZ1qZ1O1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ', 'Priya Accountant', 'accountant1@construction.com', '9876543218', 'Accountant', 1, NULL),
('accountant2', '$2a$11$8K1p/a0dL4fG1J1qZ1qZ1O1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ1qZ', 'Vikram Accountant', 'accountant2@construction.com', '9876543219', 'Accountant', 1, NULL)
ON DUPLICATE KEY UPDATE Username=VALUES(Username);

-- Seed User Wise Construction Sites
-- Admin has access to all sites
INSERT INTO MST_UserWiseConstructionSite (UserID, SiteID, IsActive, CreatedByUserID)
SELECT 1, SiteID, 1, NULL FROM MST_ConstructionSite
ON DUPLICATE KEY UPDATE UserID=VALUES(UserID);

-- Supervisor1 has access to SITE-001 and SITE-002
INSERT INTO MST_UserWiseConstructionSite (UserID, SiteID, IsActive, CreatedByUserID) VALUES
(2, 1, 1, NULL),
(2, 2, 1, NULL)
ON DUPLICATE KEY UPDATE UserID=VALUES(UserID);

-- Supervisor2 has access to SITE-003
INSERT INTO MST_UserWiseConstructionSite (UserID, SiteID, IsActive, CreatedByUserID) VALUES
(3, 3, 1, NULL)
ON DUPLICATE KEY UPDATE UserID=VALUES(UserID);

-- Accountants have access to all sites
INSERT INTO MST_UserWiseConstructionSite (UserID, SiteID, IsActive, CreatedByUserID)
SELECT 4, SiteID, 1, NULL FROM MST_ConstructionSite
ON DUPLICATE KEY UPDATE UserID=VALUES(UserID);

INSERT INTO MST_UserWiseConstructionSite (UserID, SiteID, IsActive, CreatedByUserID)
SELECT 5, SiteID, 1, NULL FROM MST_ConstructionSite
ON DUPLICATE KEY UPDATE UserID=VALUES(UserID);

-- =============================================
-- SAMPLE OPERATIONAL DATA
-- =============================================

-- Sample Material Receipts
INSERT INTO OPE_MaterialReceipt (ReceiptNumber, ReceiptDate, SiteID, VendorID, MaterialID, Quantity, Rate, InvoiceNumber, InvoiceDate, ChallanNumber, ChallanDate, VehicleNumber, Remarks, IsApproved, ApprovedByUserID, ApprovedDate, CreatedByUserID) VALUES
('RCPT-2024-001', '2024-01-15', 1, 1, 1, 500.00, 450.00, 'INV-001', '2024-01-15', 'CH-001', '2024-01-15', 'MH01AB1234', 'Initial cement supply', 1, 1, '2024-01-16', 1),
('RCPT-2024-002', '2024-01-20', 2, 2, 2, 1000.00, 55000.00, 'INV-002', '2024-01-20', 'CH-002', '2024-01-20', 'MH02CD5678', 'Steel rods for foundation', 1, 1, '2024-01-21', 1),
('RCPT-2024-003', '2024-02-01', 3, 3, 3, 2000.00, 1200.00, 'INV-003', '2024-02-01', 'CH-003', '2024-02-01', 'MH03EF9012', 'Sand delivery', 1, 1, '2024-02-02', 1)
ON DUPLICATE KEY UPDATE ReceiptNumber=VALUES(ReceiptNumber);

-- Sample Material Transfers
INSERT INTO OPE_MaterialTransfer (TransferNumber, TransferDate, FromSiteID, ToSiteID, MaterialID, Quantity, Remarks, IsApproved, ApprovedByUserID, ApprovedDate, CreatedByUserID) VALUES
('TRF-2024-001', '2024-02-10', 1, 2, 1, 100.00, 'Transfer cement to site 2', 1, 1, '2024-02-11', 1),
('TRF-2024-002', '2024-02-15', 2, 3, 2, 200.00, 'Transfer steel to site 3', 1, 1, '2024-02-16', 1)
ON DUPLICATE KEY UPDATE TransferNumber=VALUES(TransferNumber);

-- Sample Material Consumption
INSERT INTO OPE_MaterialConsumption (ConsumptionNumber, ConsumptionDate, SiteID, MaterialID, WorkTypeID, Quantity, Remarks, IsApproved, ApprovedByUserID, ApprovedDate, CreatedByUserID) VALUES
('CONS-2024-001', '2024-02-05', 1, 1, 1, 50.00, 'Foundation work cement consumption', 1, 1, '2024-02-06', 1),
('CONS-2024-002', '2024-02-08', 2, 2, 2, 100.00, 'Structural work steel consumption', 1, 1, '2024-02-09', 1),
('CONS-2024-003', '2024-02-12', 3, 3, 3, 300.00, 'Brick work sand consumption', 1, 1, '2024-02-13', 1)
ON DUPLICATE KEY UPDATE ConsumptionNumber=VALUES(ConsumptionNumber);

-- Sample Vendor Payments
INSERT INTO OPE_VendorPayment (PaymentNumber, PaymentDate, VendorID, Amount, PaymentMode, ReferenceNumber, BankName, BranchName, AccountNumber, Remarks, IsApproved, ApprovedByUserID, ApprovedDate, CreatedByUserID) VALUES
('PAY-2024-001', '2024-01-25', 1, 225000.00, 'NEFT', 'NEFT123456', 'HDFC Bank', 'Mumbai Main', '1234567890', 'Payment for cement invoice', 1, 4, '2024-01-26', 4),
('PAY-2024-002', '2024-01-28', 2, 55000000.00, 'RTGS', 'RTGS789012', 'ICICI Bank', 'Pune Branch', '0987654321', 'Payment for steel invoice', 1, 4, '2024-01-29', 4),
('PAY-2024-003', '2024-02-05', 3, 2400000.00, 'Cheque', 'CHEQ345678', 'SBI Bank', 'Nagpur', '5678901234', 'Payment for sand invoice', 1, 4, '2024-02-06', 4)
ON DUPLICATE KEY UPDATE PaymentNumber=VALUES(PaymentNumber);

-- =============================================
-- SAMPLE ICJ (STOCK LEDGER) ENTRIES
-- =============================================

-- ICJ entries for Receipt RCPT-2024-001
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-01-15', 1, 1, 'Receipt', 1, 'RCPT-2024-001', 500.00, 0.00, 500.00, 'Material receipt');

-- ICJ entries for Receipt RCPT-2024-002
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-01-20', 2, 2, 'Receipt', 2, 'RCPT-2024-002', 1000.00, 0.00, 1000.00, 'Material receipt');

-- ICJ entries for Receipt RCPT-2024-003
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-01', 3, 3, 'Receipt', 3, 'RCPT-2024-003', 2000.00, 0.00, 2000.00, 'Material receipt');

-- ICJ entries for Consumption CONS-2024-001
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-05', 1, 1, 'Consumption', 1, 'CONS-2024-001', 0.00, 50.00, 450.00, 'Material consumption');

-- ICJ entries for Consumption CONS-2024-002
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-08', 2, 2, 'Consumption', 2, 'CONS-2024-002', 0.00, 100.00, 900.00, 'Material consumption');

-- ICJ entries for Consumption CONS-2024-003
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-12', 3, 3, 'Consumption', 3, 'CONS-2024-003', 0.00, 300.00, 1700.00, 'Material consumption');

-- ICJ entries for Transfer TRF-2024-001 (Transfer Out from Site 1)
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-10', 1, 1, 'TransferOut', 1, 'TRF-2024-001', 0.00, 100.00, 350.00, 'Material transfer out');

-- ICJ entries for Transfer TRF-2024-001 (Transfer In to Site 2)
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-10', 2, 1, 'TransferIn', 1, 'TRF-2024-001', 100.00, 0.00, 100.00, 'Material transfer in');

-- ICJ entries for Transfer TRF-2024-002 (Transfer Out from Site 2)
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-15', 2, 2, 'TransferOut', 2, 'TRF-2024-002', 0.00, 200.00, 700.00, 'Material transfer out');

-- ICJ entries for Transfer TRF-2024-002 (Transfer In to Site 3)
INSERT INTO OPE_ICJ (TransactionDate, SiteID, MaterialID, TransactionType, ReferenceID, ReferenceNumber, InwardQuantity, OutwardQuantity, BalanceQuantity, Remarks) VALUES
('2024-02-15', 3, 2, 'TransferIn', 2, 'TRF-2024-002', 200.00, 0.00, 200.00, 'Material transfer in');
