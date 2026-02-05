using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;

public class DeleteDishOfRestaurantCommandHandler : IRequestHandler<DeleteDishOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly ILogger<DeleteDishOfRestaurantCommandHandler> _logger;

    public DeleteDishOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                ILogger<DeleteDishOfRestaurantCommandHandler> logger)
    {
        _dishRepository = dishRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteDishOfRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.DishId);
        
        var isDishDeleted = await _dishRepository.DeleteAsync(request.RestaurantId, request.DishId, cancellationToken);

        if (!isDishDeleted)
        {
            throw new DishNotFoundException(request.RestaurantId, request.DishId);
        }
        
        _logger.LogInformation("Deleted Dish with id = {DishId} from Restaurant with id = {RestaurantId}",
                                request.DishId, 
                                request.RestaurantId);
    }
}