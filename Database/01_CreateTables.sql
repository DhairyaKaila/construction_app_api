-- Construction Material Management System Database Schema
-- MySQL Database Creation Script

-- Create Database
CREATE DATABASE IF NOT EXISTS metromultiprint_enc CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE metromultiprint_enc;

-- =============================================
-- MASTER TABLES
-- =============================================

-- SEC_User Table
CREATE TABLE IF NOT EXISTS SEC_User (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Mobile VARCHAR(20) NOT NULL UNIQUE,
    Role ENUM('Admin', 'SiteSupervisor', 'Accountant') NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (Username),
    INDEX idx_email (Email),
    INDEX idx_mobile (Mobile),
    INDEX idx_role (Role),
    CONSTRAINT chk_user_email CHECK (Email REGEXP '^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$'),
    CONSTRAINT chk_user_mobile CHECK (Mobile REGEXP '^[0-9]{10}$')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_ConstructionSite Table
CREATE TABLE IF NOT EXISTS MST_ConstructionSite (
    SiteID INT AUTO_INCREMENT PRIMARY KEY,
    SiteName VARCHAR(200) NOT NULL,
    SiteCode VARCHAR(50) NOT NULL UNIQUE,
    Address TEXT,
    City VARCHAR(100),
    State VARCHAR(100),
    Pincode VARCHAR(10),
    ContactPerson VARCHAR(100),
    ContactNumber VARCHAR(20),
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_site_code (SiteCode),
    INDEX idx_site_name (SiteName),
    INDEX idx_city (City),
    CONSTRAINT chk_site_pincode CHECK (Pincode REGEXP '^[0-9]{6}$')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_UserWiseConstructionSite Table
CREATE TABLE IF NOT EXISTS MST_UserWiseConstructionSite (
    UserSiteID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    SiteID INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY uk_user_site (UserID, SiteID),
    INDEX idx_user_id (UserID),
    INDEX idx_site_id (SiteID),
    CONSTRAINT fk_user_site_user FOREIGN KEY (UserID) REFERENCES SEC_User(UserID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_user_site_site FOREIGN KEY (SiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_Unit Table
CREATE TABLE IF NOT EXISTS MST_Unit (
    UnitID INT AUTO_INCREMENT PRIMARY KEY,
    UnitName VARCHAR(50) NOT NULL UNIQUE,
    UnitSymbol VARCHAR(10) NOT NULL UNIQUE,
    Description VARCHAR(200),
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_unit_name (UnitName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_Material Table
CREATE TABLE IF NOT EXISTS MST_Material (
    MaterialID INT AUTO_INCREMENT PRIMARY KEY,
    MaterialName VARCHAR(200) NOT NULL,
    MaterialCode VARCHAR(50) NOT NULL UNIQUE,
    Description TEXT,
    Category VARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_material_code (MaterialCode),
    INDEX idx_material_name (MaterialName),
    INDEX idx_category (Category)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_Vendor Table
CREATE TABLE IF NOT EXISTS MST_Vendor (
    VendorID INT AUTO_INCREMENT PRIMARY KEY,
    VendorName VARCHAR(200) NOT NULL,
    VendorCode VARCHAR(50) NOT NULL UNIQUE,
    Address TEXT,
    City VARCHAR(100),
    State VARCHAR(100),
    Pincode VARCHAR(10),
    GSTNumber VARCHAR(15) UNIQUE,
    PANNumber VARCHAR(10),
    ContactPerson VARCHAR(100),
    ContactNumber VARCHAR(20),
    Email VARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_vendor_code (VendorCode),
    INDEX idx_vendor_name (VendorName),
    INDEX idx_gst (GSTNumber),
    CONSTRAINT chk_vendor_gst CHECK (GSTNumber REGEXP '^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[1-9A-Za-z]{1}[Z]{1}[0-9A-Za-z]{1}$'),
    CONSTRAINT chk_vendor_pan CHECK (PANNumber REGEXP '^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$'),
    CONSTRAINT chk_vendor_pincode CHECK (Pincode REGEXP '^[0-9]{6}$')
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- MST_WorkTypes Table
CREATE TABLE IF NOT EXISTS MST_WorkTypes (
    WorkTypeID INT AUTO_INCREMENT PRIMARY KEY,
    WorkTypeName VARCHAR(200) NOT NULL,
    WorkTypeCode VARCHAR(50) NOT NULL UNIQUE,
    Description TEXT,
    IsActive BIT DEFAULT 1,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_work_type_code (WorkTypeCode),
    INDEX idx_work_type_name (WorkTypeName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- OPERATIONAL TABLES
-- =============================================

-- OPE_MaterialReceipt Table
CREATE TABLE IF NOT EXISTS OPE_MaterialReceipt (
    ReceiptID INT AUTO_INCREMENT PRIMARY KEY,
    ReceiptNumber VARCHAR(50) NOT NULL UNIQUE,
    ReceiptDate DATE NOT NULL,
    SiteID INT NOT NULL,
    VendorID INT NOT NULL,
    MaterialID INT NOT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    Rate DECIMAL(18,2) NOT NULL,
    Amount DECIMAL(18,2) GENERATED ALWAYS AS (Quantity * Rate) STORED,
    InvoiceNumber VARCHAR(50),
    InvoiceDate DATE,
    ChallanNumber VARCHAR(50),
    ChallanDate DATE,
    VehicleNumber VARCHAR(20),
    Remarks TEXT,
    ChallanPhoto VARCHAR(500),
    IsApproved BIT DEFAULT 0,
    ApprovedByUserID INT NULL,
    ApprovedDate DATETIME NULL,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_receipt_number (ReceiptNumber),
    INDEX idx_receipt_date (ReceiptDate),
    INDEX idx_site_id (SiteID),
    INDEX idx_vendor_id (VendorID),
    INDEX idx_material_id (MaterialID),
    INDEX idx_invoice_number (InvoiceNumber),
    CONSTRAINT chk_receipt_quantity CHECK (Quantity > 0),
    CONSTRAINT chk_receipt_rate CHECK (Rate > 0),
    CONSTRAINT fk_receipt_site FOREIGN KEY (SiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_receipt_vendor FOREIGN KEY (VendorID) REFERENCES MST_Vendor(VendorID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_receipt_material FOREIGN KEY (MaterialID) REFERENCES MST_Material(MaterialID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_receipt_approved_by FOREIGN KEY (ApprovedByUserID) REFERENCES SEC_User(UserID) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- OPE_MaterialTransfer Table
CREATE TABLE IF NOT EXISTS OPE_MaterialTransfer (
    TransferID INT AUTO_INCREMENT PRIMARY KEY,
    TransferNumber VARCHAR(50) NOT NULL UNIQUE,
    TransferDate DATE NOT NULL,
    FromSiteID INT NOT NULL,
    ToSiteID INT NOT NULL,
    MaterialID INT NOT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    Remarks TEXT,
    IsApproved BIT DEFAULT 0,
    ApprovedByUserID INT NULL,
    ApprovedDate DATETIME NULL,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_transfer_number (TransferNumber),
    INDEX idx_transfer_date (TransferDate),
    INDEX idx_from_site (FromSiteID),
    INDEX idx_to_site (ToSiteID),
    INDEX idx_material_id (MaterialID),
    CONSTRAINT chk_transfer_quantity CHECK (Quantity > 0),
    CONSTRAINT fk_transfer_from_site FOREIGN KEY (FromSiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_transfer_to_site FOREIGN KEY (ToSiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_transfer_material FOREIGN KEY (MaterialID) REFERENCES MST_Material(MaterialID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_transfer_approved_by FOREIGN KEY (ApprovedByUserID) REFERENCES SEC_User(UserID) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- OPE_MaterialConsumption Table
CREATE TABLE IF NOT EXISTS OPE_MaterialConsumption (
    ConsumptionID INT AUTO_INCREMENT PRIMARY KEY,
    ConsumptionNumber VARCHAR(50) NOT NULL UNIQUE,
    ConsumptionDate DATE NOT NULL,
    SiteID INT NOT NULL,
    MaterialID INT NOT NULL,
    WorkTypeID INT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    Remarks TEXT,
    IsApproved BIT DEFAULT 0,
    ApprovedByUserID INT NULL,
    ApprovedDate DATETIME NULL,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_consumption_number (ConsumptionNumber),
    INDEX idx_consumption_date (ConsumptionDate),
    INDEX idx_site_id (SiteID),
    INDEX idx_material_id (MaterialID),
    INDEX idx_work_type_id (WorkTypeID),
    CONSTRAINT chk_consumption_quantity CHECK (Quantity > 0),
    CONSTRAINT fk_consumption_site FOREIGN KEY (SiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_consumption_material FOREIGN KEY (MaterialID) REFERENCES MST_Material(MaterialID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_consumption_work_type FOREIGN KEY (WorkTypeID) REFERENCES MST_WorkTypes(WorkTypeID) ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT fk_consumption_approved_by FOREIGN KEY (ApprovedByUserID) REFERENCES SEC_User(UserID) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- OPE_VendorPayment Table
CREATE TABLE IF NOT EXISTS OPE_VendorPayment (
    PaymentID INT AUTO_INCREMENT PRIMARY KEY,
    PaymentNumber VARCHAR(50) NOT NULL UNIQUE,
    PaymentDate DATE NOT NULL,
    VendorID INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMode ENUM('Cash', 'Cheque', 'NEFT', 'RTGS', 'UPI') NOT NULL,
    ReferenceNumber VARCHAR(50),
    BankName VARCHAR(100),
    BranchName VARCHAR(100),
    AccountNumber VARCHAR(20),
    Remarks TEXT,
    IsApproved BIT DEFAULT 0,
    ApprovedByUserID INT NULL,
    ApprovedDate DATETIME NULL,
    CreatedByUserID INT NULL,
    ModifiedByUserID INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_payment_number (PaymentNumber),
    INDEX idx_payment_date (PaymentDate),
    INDEX idx_vendor_id (VendorID),
    INDEX idx_payment_mode (PaymentMode),
    CONSTRAINT chk_payment_amount CHECK (Amount > 0),
    CONSTRAINT fk_payment_vendor FOREIGN KEY (VendorID) REFERENCES MST_Vendor(VendorID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_payment_approved_by FOREIGN KEY (ApprovedByUserID) REFERENCES SEC_User(UserID) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- OPE_ICJ (Inward/Consumption/Journal) Table - Stock Ledger
CREATE TABLE IF NOT EXISTS OPE_ICJ (
    ICJID INT AUTO_INCREMENT PRIMARY KEY,
    TransactionDate DATE NOT NULL,
    SiteID INT NOT NULL,
    MaterialID INT NOT NULL,
    TransactionType ENUM('Receipt', 'TransferIn', 'TransferOut', 'Consumption') NOT NULL,
    ReferenceID INT NOT NULL COMMENT 'ReceiptID, TransferID, or ConsumptionID',
    ReferenceNumber VARCHAR(50) NOT NULL,
    InwardQuantity DECIMAL(18,2) DEFAULT 0,
    OutwardQuantity DECIMAL(18,2) DEFAULT 0,
    BalanceQuantity DECIMAL(18,2) NOT NULL,
    Remarks TEXT,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_transaction_date (TransactionDate),
    INDEX idx_site_id (SiteID),
    INDEX idx_material_id (MaterialID),
    INDEX idx_transaction_type (TransactionType),
    INDEX idx_reference_id (ReferenceID),
    INDEX idx_reference_number (ReferenceNumber),
    CONSTRAINT fk_icj_site FOREIGN KEY (SiteID) REFERENCES MST_ConstructionSite(SiteID) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_icj_material FOREIGN KEY (MaterialID) REFERENCES MST_Material(MaterialID) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- OPE_Attachment Table
CREATE TABLE IF NOT EXISTS OPE_Attachment (
    AttachmentID INT AUTO_INCREMENT PRIMARY KEY,
    EntityType ENUM('MaterialReceipt', 'MaterialTransfer', 'MaterialConsumption', 'VendorPayment') NOT NULL,
    EntityID INT NOT NULL,
    FileName VARCHAR(255) NOT NULL,
    FilePath VARCHAR(500) NOT NULL,
    FileSize BIGINT NOT NULL COMMENT 'Size in bytes',
    FileType VARCHAR(50) NOT NULL,
    UploadedByUserID INT NULL,
    UploadedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_entity_type (EntityType),
    INDEX idx_entity_id (EntityID),
    INDEX idx_uploaded_by (UploadedByUserID),
    CONSTRAINT fk_attachment_uploaded_by FOREIGN KEY (UploadedByUserID) REFERENCES SEC_User(UserID) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
