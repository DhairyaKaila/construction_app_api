namespace ConstructionManagement.Application.DTOs;

/// <summary>
/// Generic paginated response model
/// </summary>
/// <typeparam name="T">Type of data items</typeparam>
public class PagedResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public List<T> Data { get; set; } = new List<T>();
}

/// <summary>
/// Paginated response with search keyword
/// </summary>
/// <typeparam name="T">Type of data items</typeparam>
public class SearchPagedResponse<T>
{
    public string Keyword { get; set; } = string.Empty;
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public List<T> Data { get; set; } = new List<T>();
}
