using Restaurants.Application.Interfaces;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Services;

internal class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;

    public RestaurantService(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

    public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetAllAsync();
        return restaurants;
    }

    public async Task<Restaurant> GetRestaurantAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id);

        if (restaurant is null)
        {
            throw new EntityNotFoundException(nameof(Restaurant), id);
        }
        
        return restaurant;
    }
}