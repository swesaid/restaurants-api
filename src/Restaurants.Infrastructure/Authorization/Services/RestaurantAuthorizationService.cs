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

        if (!_userContext.IsAuthenticated || !_userContext.UserId.HasValue)
        {
            _logger.LogAuthorizationServiceFailure(nameof(RestaurantAuthorizationService));
            return false;
        }

        _logger.LogAuthorizationAttempt(nameof(RestaurantAuthorizationService), _userContext.UserId.Value, restaurant.Id);
        
        if (_userContext.IsInRole(Roles.Admin) || restaurant.OwnerId == _userContext.UserId)
        {
            return true;
        }
        
        _logger.LogAuthorizationServiceFailure(nameof(RestaurantAuthorizationService), _userContext.UserId.Value, restaurant.Id);
        return false;
    }
}