using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync();
    Task<Restaurant?> GetByIdAsync(int id);
    Task<int> AddAsync(Restaurant restaurant);
    Task<bool> DeleteAsync(int id);
    void Update(Restaurant restaurant); 
    Task SaveChangesAsync();
}