namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Entity type enum for attachments
/// </summary>
public enum EntityType
{
    MaterialReceipt,
    MaterialTransfer,
    MaterialConsumption,
    VendorPayment
}

/// <summary>
/// Transaction type enum for ICJ
/// </summary>
public enum TransactionType
{
    Receipt,
    TransferIn,
    TransferOut,
    Consumption
}

/// <summary>
/// User role enum
/// </summary>
public enum UserRole
{
    Admin,
    SiteSupervisor,
    Accountant
}
