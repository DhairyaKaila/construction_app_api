namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Material create DTO
/// </summary>
public class CreateMaterialDto
{
    public string MaterialName { get; set; } = string.Empty;
    public string MaterialCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Material update DTO
/// </summary>
public class UpdateMaterialDto
{
    public string MaterialName { get; set; } = string.Empty;
    public string MaterialCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Material response DTO
/// </summary>
public class MaterialResponseDto
{
    public int MaterialID { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public string MaterialCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}
