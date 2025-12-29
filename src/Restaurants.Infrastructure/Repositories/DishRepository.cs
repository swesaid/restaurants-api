using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;

internal class DishRepository : IDishRepository
{
    private readonly RestaurantDbContext _context;

    public DishRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<Dish?> GetByIdsAsync(int restaurantId, int dishId)
    {
        return await _context.Dishes.AsNoTracking()
                                    .FirstOrDefaultAsync(d => d.RestaurantId == restaurantId &&
                                                                   d.Id == dishId);
    }

    public async Task AddAsync(Dish dish)
    {
        ArgumentNullException.ThrowIfNull(dish);
        
        await _context.Dishes.AddAsync(dish);
    }

    public async Task<bool> DeleteByIdsAsync(int restaurantId, int dishId)
    {
        int numberOfDeletedRows = await _context.Dishes.Where(d => d.RestaurantId == restaurantId && d.Id == dishId)
                                                       .ExecuteDeleteAsync();

        return numberOfDeletedRows != 0;
    }

    public async Task<int> DeleteAllByIdAsync(int restaurantId)
    {
        return await _context.Dishes.Where(d => d.RestaurantId == restaurantId)
                                    .ExecuteDeleteAsync();
    }

    public void Update(Dish dish)
    {
        ArgumentNullException.ThrowIfNull(dish);
        
        _context.Dishes.Update(dish);
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}