using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IDishRepository
{
    Task<Dish?> GetByIdsAsync(int restaurantId, int dishId);
    Task AddAsync(Dish dish);
    Task<bool> DeleteByIdsAsync(int restaurantId, int dishId);
    Task<int> DeleteAllByIdAsync(int restaurantId);
    void Update(Dish dish);
    Task SaveChangesAsync();
}