namespace ConstructionManagement.Domain.Entities;

/// <summary>
/// Base entity with audit columns
/// </summary>
public abstract class BaseEntity
{
    public long? CreatedByUserID { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public long? ModifiedByUserID { get; set; }
    public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
}
