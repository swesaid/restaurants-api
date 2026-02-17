using System.Linq.Expressions;

namespace Restaurants.Application.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplySorting<T>(
        this IQueryable<T> query, 
        string? sortBy, 
        string? sortOrder,
        Dictionary<string, Expression<Func<T, object?>>> columns,
        Expression<Func<T, object>> defaultSortColumn)
    {
        if (string.IsNullOrWhiteSpace(sortBy) || !columns.TryGetValue(sortBy, out var selectedColumn))
        {
            return query.OrderBy(defaultSortColumn);
        }

        bool isDescending = sortOrder?.Equals("desc", StringComparison.OrdinalIgnoreCase) ?? false;

        return isDescending
            ? query.OrderByDescending(selectedColumn)
            : query.OrderBy(selectedColumn);
    }
}