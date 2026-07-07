namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Unit create DTO
/// </summary>
public class CreateUnitDto
{
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Unit update DTO
/// </summary>
public class UpdateUnitDto
{
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Unit response DTO
/// </summary>
public class UnitResponseDto
{
    public int UnitID { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public string UnitSymbol { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}
