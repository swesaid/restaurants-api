using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repositories;

internal class RestaurantRepository : IRestaurantRepository
{
    private readonly RestaurantDbContext _context;

    public RestaurantRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Restaurants.AsNoTracking()
                                     .Include(x => x.Dishes)
                                     .ToListAsync(cancellationToken);

    public async Task<Restaurant?> GetByIdAsync(int id, CancellationToken cancellationToken = default) 
        => await _context.Restaurants.Include(x => x.Dishes)
                                     .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
       ArgumentNullException.ThrowIfNull(restaurant);
       
       await _context.Restaurants.AddAsync(restaurant, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var restaurant = await _context.Restaurants.Include(x => x.Dishes)
                                                   .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (restaurant is null)
        {
            return false;
        }
        
        _context.Restaurants.Remove(restaurant);
        
        return true;
    }

    public void Update(Restaurant restaurant)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        
        _context.Restaurants.Update(restaurant);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants.AsNoTracking()
                                         .AnyAsync(x => x.Id == id, 
                                                   cancellationToken);
    }
    
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) 
            => await _context.SaveChangesAsync(cancellationToken);
    
}
