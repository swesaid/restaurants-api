using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants;

public interface IRestaurantAuthorizationService
{
    bool Authorize(Restaurant restaurant);
}