using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Work type create request
/// </summary>
public class CreateWorkTypeRequest
{
    /// <summary>
    /// Human-readable display name of the work type.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string WorkTypeName { get; set; } = string.Empty;
    /// <summary>
    /// Unique business code for the work type.
    /// </summary>

    [Required]
    [MaxLength(50)]
    public string WorkTypeCode { get; set; } = string.Empty;

    /// <summary>
    /// Optional description for the work type.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Indicates whether the work type should be active at creation time.
    /// </summary>

    [DefaultValue(true)]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Optional in request payload. The API persists the authenticated JWT user id.
    /// </summary>
    public long? CreatedByUserID { get; set; }

    /// <summary>
    /// Optional in request payload. The API persists the authenticated JWT user id.
    /// </summary>
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Work type update DTO
/// </summary>
public class UpdateWorkTypeDto
{
    [Required]
    [MaxLength(200)]
    public string WorkTypeName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string WorkTypeCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    /// <summary>
    /// Indicates whether the work type should remain active after update.
    /// </summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// Work type response DTO
/// </summary>
public class WorkTypeResponseDto
{
    public int WorkTypeID { get; set; }
    public string WorkTypeName { get; set; } = string.Empty;
    public string WorkTypeCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}
