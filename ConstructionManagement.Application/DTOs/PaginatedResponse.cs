namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Generic paginated response wrapper
/// </summary>
/// <typeparam name="T">Type of data items</typeparam>
public class PaginatedResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public List<T> Data { get; set; } = new();
}
