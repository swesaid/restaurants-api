using System.Linq.Expressions;
using Restaurants.Application.Common.Models;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Extensions;

public static class RestaurantQueryExtensions
{
    private static readonly Dictionary<string, Expression<Func<Restaurant, object?>>> Selectors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Name"] = r => r.Name,
        ["City"] = r => r.Address != null ? r.Address.City : null,
        ["Category"] = r => r.CategoryId
    };
    
    public static IQueryable<Restaurant> Filter(this IQueryable<Restaurant> query, RestaurantQueryParameters queryParameters)
    {
        ArgumentNullException.ThrowIfNull(query);
        
        if (queryParameters.SelectedCategoryIds.Count != 0)
        {
            query = query.Where(r => queryParameters.SelectedCategoryIds.Contains(r.CategoryId));
        }

        if (queryParameters.HasDelivery.HasValue)
        {
            query = query.Where(r => r.HasDelivery == queryParameters.HasDelivery);
        }
        
        return query;
    }

    public static IQueryable<Restaurant> Search(this IQueryable<Restaurant> query, string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
        {
            return query;
        }
        return query.Where(r => r.Name.Contains(searchTerm));
    }

    public static IQueryable<Restaurant> Sort(this IQueryable<Restaurant> query, string sortBy, string sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortBy) || !Selectors.TryGetValue(sortBy, out var selector))
        {
            return query.OrderBy(r => r.Id);
        }

        if (sortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
        {
            return query.OrderByDescending(selector);
        }
        return query.OrderBy(selector);
    }
}