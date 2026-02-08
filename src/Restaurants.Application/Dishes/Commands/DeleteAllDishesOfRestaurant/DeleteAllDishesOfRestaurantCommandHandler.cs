using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;

public class DeleteAllDishesOfRestaurantCommandHandler : IRequestHandler<DeleteAllDishesOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly ILogger<DeleteAllDishesOfRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public DeleteAllDishesOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                     IRepository<Restaurant> restaurantRepository, 
                                                     ILogger<DeleteAllDishesOfRestaurantCommandHandler> logger, 
                                                     IRestaurantAuthorizationService authorizationService)
    {
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task Handle(DeleteAllDishesOfRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);

        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.RestaurantId, 
                                                                  track: false, 
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }
        
        if (!_authorizationService.Authorize(restaurant))
        {
            throw new ForbiddenException("You are not authorized to delete any of the dishes of this restaurant.");
        }
        
        int deletedRows = await _dishRepository.DeleteAllForRestaurantAsync(request.RestaurantId, cancellationToken);
        
        _logger.LogInformation("Deleted {DeletedRows} dishes for restaurant {RestaurantId}", 
                                deletedRows, 
                                request.RestaurantId);
    }
}