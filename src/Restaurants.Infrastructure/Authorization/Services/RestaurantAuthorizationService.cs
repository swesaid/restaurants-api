using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Authorization.Services;

internal class RestaurantAuthorizationService : IRestaurantAuthorizationService
{
    private readonly IUserContext _userContext;
    private readonly ILogger<RestaurantAuthorizationService> _logger;

    public RestaurantAuthorizationService(IUserContext userContext, 
                                          ILogger<RestaurantAuthorizationService> logger)
    {
        _userContext = userContext;
        _logger = logger;
    }

    public bool Authorize(Restaurant restaurant)
    {
        ArgumentNullException.ThrowIfNull(restaurant);

        _logger.LogInformation("Authorizing User with id = {UserId} for access to Restaurant with id = {RestaurantId}", 
                                _userContext.UserId, 
                                restaurant.Id);   

        if (_userContext.IsInRole(Roles.Admin) || restaurant.OwnerId == _userContext.UserId)
        {
            return true;
        }
        
        _logger.LogWarning("Authorization failed: User with id = {UserId} is not the owner of Restaurant with id = {RestaurantId}", 
                            _userContext.UserId, 
                            restaurant.Id);
        return false;
    }
}