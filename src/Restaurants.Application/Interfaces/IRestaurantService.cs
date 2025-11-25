using Restaurants.Domain.Entities;

namespace Restaurants.Application.Interfaces;

public interface IRestaurantService
{
    Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();
    Task<Restaurant> GetRestaurantAsync(int id);
}