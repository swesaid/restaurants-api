using System.Linq.Expressions;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Extensions;

public static class DishQueryExtensions
{
    private static readonly Dictionary<string, Expression<Func<Dish, object?>>> Selectors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Name"] = d => d.Name,
        ["Price"] = d => d.Price,
        ["KiloCalories"] = d => d.KiloCalories
    };
    
    public static IQueryable<Dish> Search(this IQueryable<Dish> query, string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
        {
            return query;
        }
        return query.Where(r => r.Name.Contains(searchTerm));
    }
    
    public static IQueryable<Dish> Sort(this IQueryable<Dish> query, string sortBy, string sortOrder)
    {
        return query.ApplySorting(sortBy, sortOrder, Selectors, d => d.Id);
    }
}