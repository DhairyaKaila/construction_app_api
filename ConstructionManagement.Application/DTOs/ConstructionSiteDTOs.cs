namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Construction site create DTO
/// </summary>
public class CreateConstructionSiteDto
{
    public string SiteName { get; set; } = string.Empty;
    public string SiteCode { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Construction site update DTO
/// </summary>
public class UpdateConstructionSiteDto
{
    public string SiteName { get; set; } = string.Empty;
    public string SiteCode { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Construction site response DTO
/// </summary>
public class ConstructionSiteResponseDto
{
    public int SiteID { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string SiteCode { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public long? CreatedByUserID { get; set; }
    public long? ModifiedByUserID { get; set; }
}

/// <summary>
/// Construction site simple DTO (ID and Name only)
/// </summary>
public class ConstructionSiteSimpleDto
{
    public int SiteID { get; set; }
    public string SiteName { get; set; } = string.Empty;
}
