using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConstructionManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitColumnToMaterialReceipt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_ConstructionSite",
                columns: table => new
                {
                    SiteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    SiteName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SiteCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    City = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    State = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Pincode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactPerson = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_ConstructionSite", x => x.SiteID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_Unit",
                columns: table => new
                {
                    UnitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UnitName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UnitSymbol = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_Unit", x => x.UnitID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_Vendor",
                columns: table => new
                {
                    VendorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    VendorName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VendorCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    City = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    State = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Pincode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    GSTNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PANNumber = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactPerson = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_Vendor", x => x.VendorID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_WorkTypes",
                columns: table => new
                {
                    WorkTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    WorkTypeName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WorkTypeCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_WorkTypes", x => x.WorkTypeID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SEC_User",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Mobile = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SEC_User", x => x.UserID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_Material",
                columns: table => new
                {
                    MaterialID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MaterialName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaterialCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_Material", x => x.MaterialID);
                    table.ForeignKey(
                        name: "FK_MST_Material_MST_Unit_UnitID",
                        column: x => x.UnitID,
                        principalTable: "MST_Unit",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MST_UserWiseConstructionSite",
                columns: table => new
                {
                    UserSiteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    SiteID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_UserWiseConstructionSite", x => x.UserSiteID);
                    table.ForeignKey(
                        name: "FK_MST_UserWiseConstructionSite_MST_ConstructionSite_SiteID",
                        column: x => x.SiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MST_UserWiseConstructionSite_SEC_User_UserID",
                        column: x => x.UserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_VendorPayment",
                columns: table => new
                {
                    PaymentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PaymentNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PaymentDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    VendorID = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMode = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferenceNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BankName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BranchName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AccountNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    ApprovedByUserID = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_VendorPayment", x => x.PaymentID);
                    table.ForeignKey(
                        name: "FK_OPE_VendorPayment_MST_Vendor_VendorID",
                        column: x => x.VendorID,
                        principalTable: "MST_Vendor",
                        principalColumn: "VendorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_VendorPayment_SEC_User_ApprovedByUserID",
                        column: x => x.ApprovedByUserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_ICJ",
                columns: table => new
                {
                    ICJID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TransactionDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SiteID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReferenceID = table.Column<int>(type: "int", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InwardQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutwardQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BalanceQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_ICJ", x => x.ICJID);
                    table.ForeignKey(
                        name: "FK_OPE_ICJ_MST_ConstructionSite_SiteID",
                        column: x => x.SiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_ICJ_MST_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "MST_Material",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_MaterialConsumption",
                columns: table => new
                {
                    ConsumptionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ConsumptionNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConsumptionDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SiteID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    WorkTypeID = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    ApprovedByUserID = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_MaterialConsumption", x => x.ConsumptionID);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialConsumption_MST_ConstructionSite_SiteID",
                        column: x => x.SiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialConsumption_MST_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "MST_Material",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialConsumption_MST_WorkTypes_WorkTypeID",
                        column: x => x.WorkTypeID,
                        principalTable: "MST_WorkTypes",
                        principalColumn: "WorkTypeID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialConsumption_SEC_User_ApprovedByUserID",
                        column: x => x.ApprovedByUserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_MaterialReceipt",
                columns: table => new
                {
                    ReceiptID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReceiptNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReceiptDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SiteID = table.Column<int>(type: "int", nullable: false),
                    VendorID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GST = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true, computedColumnSql: "`Quantity` * `Rate` * (1 + IFNULL(`GST`, 0) / 100)", stored: true),
                    InvoiceNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InvoiceDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ChallanNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ChallanDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    VehicleNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ChallanPhoto = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    ApprovedByUserID = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_MaterialReceipt", x => x.ReceiptID);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialReceipt_MST_ConstructionSite_SiteID",
                        column: x => x.SiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialReceipt_MST_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "MST_Material",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialReceipt_MST_Unit_UnitID",
                        column: x => x.UnitID,
                        principalTable: "MST_Unit",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialReceipt_MST_Vendor_VendorID",
                        column: x => x.VendorID,
                        principalTable: "MST_Vendor",
                        principalColumn: "VendorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialReceipt_SEC_User_ApprovedByUserID",
                        column: x => x.ApprovedByUserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_MaterialTransfer",
                columns: table => new
                {
                    TransferID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TransferNumber = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TransferDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FromSiteID = table.Column<int>(type: "int", nullable: false),
                    ToSiteID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remarks = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    ApprovedByUserID = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ModifiedByUserID = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_MaterialTransfer", x => x.TransferID);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialTransfer_MST_ConstructionSite_FromSiteID",
                        column: x => x.FromSiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialTransfer_MST_ConstructionSite_ToSiteID",
                        column: x => x.ToSiteID,
                        principalTable: "MST_ConstructionSite",
                        principalColumn: "SiteID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialTransfer_MST_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "MST_Material",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OPE_MaterialTransfer_SEC_User_ApprovedByUserID",
                        column: x => x.ApprovedByUserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OPE_Attachment",
                columns: table => new
                {
                    AttachmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EntityType = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EntityID = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FilePath = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    FileType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UploadedByUserID = table.Column<int>(type: "int", nullable: true),
                    UploadedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    MaterialConsumptionConsumptionID = table.Column<int>(type: "int", nullable: true),
                    MaterialReceiptReceiptID = table.Column<int>(type: "int", nullable: true),
                    MaterialTransferTransferID = table.Column<int>(type: "int", nullable: true),
                    VendorPaymentPaymentID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPE_Attachment", x => x.AttachmentID);
                    table.ForeignKey(
                        name: "FK_OPE_Attachment_OPE_MaterialConsumption_MaterialConsumptionCo~",
                        column: x => x.MaterialConsumptionConsumptionID,
                        principalTable: "OPE_MaterialConsumption",
                        principalColumn: "ConsumptionID");
                    table.ForeignKey(
                        name: "FK_OPE_Attachment_OPE_MaterialReceipt_MaterialReceiptReceiptID",
                        column: x => x.MaterialReceiptReceiptID,
                        principalTable: "OPE_MaterialReceipt",
                        principalColumn: "ReceiptID");
                    table.ForeignKey(
                        name: "FK_OPE_Attachment_OPE_MaterialTransfer_MaterialTransferTransfer~",
                        column: x => x.MaterialTransferTransferID,
                        principalTable: "OPE_MaterialTransfer",
                        principalColumn: "TransferID");
                    table.ForeignKey(
                        name: "FK_OPE_Attachment_OPE_VendorPayment_VendorPaymentPaymentID",
                        column: x => x.VendorPaymentPaymentID,
                        principalTable: "OPE_VendorPayment",
                        principalColumn: "PaymentID");
                    table.ForeignKey(
                        name: "FK_OPE_Attachment_SEC_User_UploadedByUserID",
                        column: x => x.UploadedByUserID,
                        principalTable: "SEC_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_MST_ConstructionSite_City",
                table: "MST_ConstructionSite",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_MST_ConstructionSite_SiteCode",
                table: "MST_ConstructionSite",
                column: "SiteCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_ConstructionSite_SiteName",
                table: "MST_ConstructionSite",
                column: "SiteName");

            migrationBuilder.CreateIndex(
                name: "IX_MST_Material_Category",
                table: "MST_Material",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_MST_Material_MaterialCode",
                table: "MST_Material",
                column: "MaterialCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_Material_MaterialName",
                table: "MST_Material",
                column: "MaterialName");

            migrationBuilder.CreateIndex(
                name: "IX_MST_Material_UnitID",
                table: "MST_Material",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_MST_Unit_UnitName",
                table: "MST_Unit",
                column: "UnitName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_Unit_UnitSymbol",
                table: "MST_Unit",
                column: "UnitSymbol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_UserWiseConstructionSite_SiteID",
                table: "MST_UserWiseConstructionSite",
                column: "SiteID");

            migrationBuilder.CreateIndex(
                name: "IX_MST_UserWiseConstructionSite_UserID",
                table: "MST_UserWiseConstructionSite",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_MST_UserWiseConstructionSite_UserID_SiteID",
                table: "MST_UserWiseConstructionSite",
                columns: new[] { "UserID", "SiteID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_Vendor_GSTNumber",
                table: "MST_Vendor",
                column: "GSTNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_Vendor_VendorCode",
                table: "MST_Vendor",
                column: "VendorCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_Vendor_VendorName",
                table: "MST_Vendor",
                column: "VendorName");

            migrationBuilder.CreateIndex(
                name: "IX_MST_WorkTypes_WorkTypeCode",
                table: "MST_WorkTypes",
                column: "WorkTypeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MST_WorkTypes_WorkTypeName",
                table: "MST_WorkTypes",
                column: "WorkTypeName");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_EntityID",
                table: "OPE_Attachment",
                column: "EntityID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_EntityType",
                table: "OPE_Attachment",
                column: "EntityType");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_MaterialConsumptionConsumptionID",
                table: "OPE_Attachment",
                column: "MaterialConsumptionConsumptionID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_MaterialReceiptReceiptID",
                table: "OPE_Attachment",
                column: "MaterialReceiptReceiptID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_MaterialTransferTransferID",
                table: "OPE_Attachment",
                column: "MaterialTransferTransferID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_UploadedByUserID",
                table: "OPE_Attachment",
                column: "UploadedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_Attachment_VendorPaymentPaymentID",
                table: "OPE_Attachment",
                column: "VendorPaymentPaymentID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_MaterialID",
                table: "OPE_ICJ",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_ReferenceID",
                table: "OPE_ICJ",
                column: "ReferenceID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_ReferenceNumber",
                table: "OPE_ICJ",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_SiteID",
                table: "OPE_ICJ",
                column: "SiteID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_TransactionDate",
                table: "OPE_ICJ",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_ICJ_TransactionType",
                table: "OPE_ICJ",
                column: "TransactionType");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_ApprovedByUserID",
                table: "OPE_MaterialConsumption",
                column: "ApprovedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_ConsumptionDate",
                table: "OPE_MaterialConsumption",
                column: "ConsumptionDate");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_ConsumptionNumber",
                table: "OPE_MaterialConsumption",
                column: "ConsumptionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_MaterialID",
                table: "OPE_MaterialConsumption",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_SiteID",
                table: "OPE_MaterialConsumption",
                column: "SiteID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialConsumption_WorkTypeID",
                table: "OPE_MaterialConsumption",
                column: "WorkTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_ApprovedByUserID",
                table: "OPE_MaterialReceipt",
                column: "ApprovedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_InvoiceNumber",
                table: "OPE_MaterialReceipt",
                column: "InvoiceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_MaterialID",
                table: "OPE_MaterialReceipt",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_ReceiptDate",
                table: "OPE_MaterialReceipt",
                column: "ReceiptDate");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_ReceiptNumber",
                table: "OPE_MaterialReceipt",
                column: "ReceiptNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_SiteID",
                table: "OPE_MaterialReceipt",
                column: "SiteID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_UnitID",
                table: "OPE_MaterialReceipt",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialReceipt_VendorID",
                table: "OPE_MaterialReceipt",
                column: "VendorID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_ApprovedByUserID",
                table: "OPE_MaterialTransfer",
                column: "ApprovedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_FromSiteID",
                table: "OPE_MaterialTransfer",
                column: "FromSiteID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_MaterialID",
                table: "OPE_MaterialTransfer",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_ToSiteID",
                table: "OPE_MaterialTransfer",
                column: "ToSiteID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_TransferDate",
                table: "OPE_MaterialTransfer",
                column: "TransferDate");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_MaterialTransfer_TransferNumber",
                table: "OPE_MaterialTransfer",
                column: "TransferNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OPE_VendorPayment_ApprovedByUserID",
                table: "OPE_VendorPayment",
                column: "ApprovedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_VendorPayment_PaymentDate",
                table: "OPE_VendorPayment",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_VendorPayment_PaymentMode",
                table: "OPE_VendorPayment",
                column: "PaymentMode");

            migrationBuilder.CreateIndex(
                name: "IX_OPE_VendorPayment_PaymentNumber",
                table: "OPE_VendorPayment",
                column: "PaymentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OPE_VendorPayment_VendorID",
                table: "OPE_VendorPayment",
                column: "VendorID");

            migrationBuilder.CreateIndex(
                name: "IX_SEC_User_Email",
                table: "SEC_User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SEC_User_Mobile",
                table: "SEC_User",
                column: "Mobile",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SEC_User_Role",
                table: "SEC_User",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_SEC_User_Username",
                table: "SEC_User",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MST_UserWiseConstructionSite");

            migrationBuilder.DropTable(
                name: "OPE_Attachment");

            migrationBuilder.DropTable(
                name: "OPE_ICJ");

            migrationBuilder.DropTable(
                name: "OPE_MaterialConsumption");

            migrationBuilder.DropTable(
                name: "OPE_MaterialReceipt");

            migrationBuilder.DropTable(
                name: "OPE_MaterialTransfer");

            migrationBuilder.DropTable(
                name: "OPE_VendorPayment");

            migrationBuilder.DropTable(
                name: "MST_WorkTypes");

            migrationBuilder.DropTable(
                name: "MST_ConstructionSite");

            migrationBuilder.DropTable(
                name: "MST_Material");

            migrationBuilder.DropTable(
                name: "MST_Vendor");

            migrationBuilder.DropTable(
                name: "SEC_User");

            migrationBuilder.DropTable(
                name: "MST_Unit");
        }
    }
}
