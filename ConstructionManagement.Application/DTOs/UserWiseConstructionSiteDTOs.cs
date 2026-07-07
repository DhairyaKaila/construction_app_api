namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// User wise construction site create DTO
/// </summary>
public class CreateUserWiseConstructionSiteDto
{
    public int UserID { get; set; }
    public int SiteID { get; set; }
}

/// <summary>
/// User wise construction site update DTO
/// </summary>
public class UpdateUserWiseConstructionSiteDto
{
    public int UserID { get; set; }
    public int SiteID { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// User wise construction site response DTO
/// </summary>
public class UserWiseConstructionSiteResponseDto
{
    public int UserSiteID { get; set; }
    public int UserID { get; set; }
    public string? Username { get; set; }
    public string? UserFullName { get; set; }
    public int SiteID { get; set; }
    public string? SiteName { get; set; }
    public string? SiteCode { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}
