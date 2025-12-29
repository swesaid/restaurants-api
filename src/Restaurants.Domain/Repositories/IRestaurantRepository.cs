using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync();
    Task<Restaurant?> GetByIdAsync(int id);
    Task AddAsync(Restaurant restaurant);
    Task<bool> DeleteAsync(int id);
    void Update(Restaurant restaurant); 
    Task<bool> ExistsAsync(int id);
    Task SaveChangesAsync();
}