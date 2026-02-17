namespace Restaurants.Application.Common.Models;

public class QueryParameters
{
    public int Page { get; set; } = ApplicationConstants.DefaultPage;
    public int PageSize { get; set; } = ApplicationConstants.DefaultPageSize;
    public string Search { get; set; } = string.Empty;
    public string SortBy { get; set; } = string.Empty;
    public string SortOrder { get; set; } = string.Empty;
}