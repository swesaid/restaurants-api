using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Interfaces;
using Restaurants.Domain.Entities;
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
        => await _context.Restaurants.Include(x => x.Dishes)
                                     .ToListAsync();

    public async Task<Restaurant?> GetByIdAsync(int id) 
        => await _context.Restaurants.Include(x => x.Dishes)
                                     .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<int> AddAsync(Restaurant restaurant)
    {
       ArgumentNullException.ThrowIfNull(restaurant);
        
        await _context.Restaurants.AddAsync(restaurant);
        await _context.SaveChangesAsync();
        
        return restaurant.Id;
    }
}