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

    public async Task<Dish?> GetAsync(int restaurantId, int dishId, CancellationToken cancellationToken = default)
    {
        return await _context.Dishes.AsNoTracking()
                                    .FirstOrDefaultAsync(d => d.RestaurantId == restaurantId &&
                                                                   d.Id == dishId, 
                                                                   cancellationToken);
    }

    public async Task AddAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dish);
        
        await _context.Dishes.AddAsync(dish, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int restaurantId, int dishId, CancellationToken cancellationToken = default)
    {
        int numberOfDeletedRows = await _context.Dishes.Where(d => d.RestaurantId == restaurantId && d.Id == dishId)
                                                       .ExecuteDeleteAsync(cancellationToken);

        return numberOfDeletedRows != 0;
    }

    public async Task<int> DeleteAllForRestaurantAsync(int restaurantId, CancellationToken cancellationToken = default)
    {
        return await _context.Dishes.Where(d => d.RestaurantId == restaurantId)
                                    .ExecuteDeleteAsync(cancellationToken);
    }

    public void Update(Dish dish)
    {
        ArgumentNullException.ThrowIfNull(dish);
        
        _context.Dishes.Update(dish);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) 
        => await _context.SaveChangesAsync(cancellationToken);
}