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

    public async Task<IEnumerable<Restaurant>> GetAllAsync()
        => await _context.Restaurants.AsNoTracking()
                                     .Include(x => x.Dishes)
                                     .ToListAsync();

    public async Task<Restaurant?> GetByIdAsync(int id) 
        => await _context.Restaurants.Include(x => x.Dishes)
                                     .FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(Restaurant restaurant)
    {
       ArgumentNullException.ThrowIfNull(restaurant);
       
       await _context.Restaurants.AddAsync(restaurant);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var restaurant = await _context.Restaurants.Include(x => x.Dishes)
                                                   .FirstOrDefaultAsync(x => x.Id == id);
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

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Restaurants.AsNoTracking()
                                         .AnyAsync(x => x.Id == id);
    }
    
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    
}
