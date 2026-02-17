namespace Restaurants.Application.Common.Models;

public class PagedResult<T> 
{
    public IReadOnlyCollection<T> Items { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalItemsCount { get; set; }
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
    public int FromItem => (Page - 1) * PageSize + 1;
    public int ToItem => Page * PageSize;

    public PagedResult(IReadOnlyCollection<T> items, int page, int pageSize, int totalItemsCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalItemsCount = totalItemsCount;
        TotalPages =  (int)Math.Ceiling((double)TotalItemsCount / PageSize);
    }
}