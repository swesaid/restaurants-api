using Microsoft.Extensions.Logging;
using Restaurants.Application.Extensions;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Infrastructure.Authorization.Services;

internal class RestaurantAuthorizationService : IRestaurantAuthorizationService
{
    private readonly IUserContext _userContext;
    private readonly ILogger<RestaurantAuthorizationService> _logger;
    private readonly IUserRepository _userRepository;

    public RestaurantAuthorizationService(IUserContext userContext, 
                                          ILogger<RestaurantAuthorizationService> logger, 
                                          IUserRepository userRepository)
    {
        _userContext = userContext;
        _logger = logger;
        _userRepository = userRepository;
    }

    public async Task<bool> AuthorizeAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(restaurant);

        if (!IsAuthenticated())
        {
            return false;
        }
        
        _logger.LogAuthorizationAttempt(nameof(RestaurantAuthorizationService), _userContext.UserId!.Value, restaurant.Id);
        
        if (_userContext.IsInRole(Roles.Admin))
        {
            return true;
        }

        if (restaurant.OwnerId == _userContext.UserId.Value && await IsOwnerAtLegalAge(cancellationToken))
        {
            return true;
        }
        
        _logger.LogAuthorizationFailure(nameof(RestaurantAuthorizationService), _userContext.UserId.Value, restaurant.Id);
        return false;
    }

    public async Task<bool> AuthorizeCreateAsync(CancellationToken cancellationToken = default)
    {
        if (!IsAuthenticated())
        {
            return false;
        }

        _logger.LogAuthorizationAttempt(nameof(RestaurantAuthorizationService), _userContext.UserId!.Value);

        if (_userContext.IsInRole(Roles.Admin))
        {
            return true;
        }
        
        if (await IsOwnerAtLegalAge(cancellationToken))
        {
            return true;
        }

        _logger.LogAuthorizationCreateFailure(nameof(RestaurantAuthorizationService), _userContext.UserId.Value);
        return false;
    }


    private async Task<bool> IsOwnerAtLegalAge(CancellationToken cancellationToken = default)
    {
        if (!_userContext.IsInRole(Roles.Owner))
        {
            return false;
        }
        
        var dateOfBirth = await _userRepository.GetDateOfBirthAsync(_userContext.UserId!.Value, cancellationToken);
        
        return dateOfBirth is not null && 
               dateOfBirth.Value.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
    }

    private bool IsAuthenticated()
    {
        if (!_userContext.IsAuthenticated || !_userContext.UserId.HasValue)
        {
            _logger.LogAuthorizationFailure(nameof(RestaurantAuthorizationService));
            return false;
        }
        return true;
    }
}