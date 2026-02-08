using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;

internal class DishRepository : Repository<Dish>, IDishRepository 
{
    public DishRepository(RestaurantDbContext context)
            : base(context)
    {
        
    }
    
    public async Task<int> DeleteAllForRestaurantAsync(int restaurantId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(d => d.RestaurantId == restaurantId)
                           .ExecuteDeleteAsync(cancellationToken);
    }
}