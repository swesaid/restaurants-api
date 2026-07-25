using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants;

public interface IRestaurantAuthorizationService
{
    Task<bool> AuthorizeAsync(Restaurant restaurant, CancellationToken cancellationToken = default);
    Task<bool> AuthorizeCreateAsync(CancellationToken cancellationToken = default);
}