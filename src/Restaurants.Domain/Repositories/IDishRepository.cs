using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IDishRepository
{
    Task<Dish?> GetAsync(int restaurantId, int dishId, CancellationToken cancellationToken = default);
    Task AddAsync(Dish dish, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int restaurantId, int dishId, CancellationToken cancellationToken = default);
    Task<int> DeleteAllForRestaurantAsync(int restaurantId, CancellationToken cancellationToken = default);
    void Update(Dish dish);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}