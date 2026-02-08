using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IDishRepository: IRepository<Dish> 
{
    Task<int> DeleteAllForRestaurantAsync(int restaurantId, CancellationToken cancellationToken = default);
}