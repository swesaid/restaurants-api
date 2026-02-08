using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly ILogger<DeleteRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public DeleteRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                          ILogger<DeleteRestaurantCommandHandler> logger, 
                                          IRestaurantAuthorizationService authorizationService)
    {
        _restaurantRepository = restaurantRepository;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Id);
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.Id, 
                                                                  track: false, 
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.Id);
        }
        
        if (!_authorizationService.Authorize(restaurant))
        {
            throw new ForbiddenException("You are not authorized to delete this restaurant.");
        }
        
        _restaurantRepository.Delete(restaurant);
        
        _logger.LogInformation("Deleted Restaurant with id = {Id}", request.Id);
        
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
    }
}