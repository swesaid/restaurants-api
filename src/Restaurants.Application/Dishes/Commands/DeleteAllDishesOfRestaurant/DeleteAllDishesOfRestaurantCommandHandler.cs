using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;

public class DeleteAllDishesOfRestaurantCommandHandler : IRequestHandler<DeleteAllDishesOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ILogger<DeleteAllDishesOfRestaurantCommandHandler> _logger;

    public DeleteAllDishesOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                     IRestaurantRepository restaurantRepository, 
                                                     ILogger<DeleteAllDishesOfRestaurantCommandHandler> logger)
    {
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteAllDishesOfRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);

        if (!await _restaurantRepository.ExistsAsync(request.RestaurantId, cancellationToken))
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }
        
        int deletedRows = await _dishRepository.DeleteAllForRestaurantAsync(request.RestaurantId, cancellationToken);
        
        _logger.LogInformation("Deleted {DeletedRows} dishes for restaurant {RestaurantId}", 
                                deletedRows, 
                                request.RestaurantId);
    }
}