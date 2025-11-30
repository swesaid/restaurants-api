using Restaurants.Domain.Entities;

namespace Restaurants.Application.Interfaces;

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync();
    Task<Restaurant?> GetByIdAsync(int id);
    Task<int> AddAsync(Restaurant restaurant);
}