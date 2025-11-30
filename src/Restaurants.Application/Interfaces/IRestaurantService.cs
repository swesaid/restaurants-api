using Restaurants.Application.DTO;

namespace Restaurants.Application.Interfaces;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync();
    Task<RestaurantDto> GetRestaurantAsync(int id);
    Task<int> CreateRestaurantAsync(CreateRestaurantDto dto);
}