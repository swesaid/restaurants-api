using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;

public class DeleteDishOfRestaurantCommandHandler : IRequestHandler<DeleteDishOfRestaurantCommand>
{
    private readonly IDishRepository _dishRepository;
    private readonly ILogger<DeleteDishOfRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public DeleteDishOfRestaurantCommandHandler(IDishRepository dishRepository, 
                                                ILogger<DeleteDishOfRestaurantCommandHandler> logger, 
                                                IRestaurantAuthorizationService authorizationService)
    {
        _dishRepository = dishRepository;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task Handle(DeleteDishOfRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.DishId);
        
        var dish = await _dishRepository.GetByIdAsync(id: request.DishId, 
                                                      include: q => q.Include(d => d.Restaurant),
                                                      track: false,
                                                      cancellationToken: cancellationToken);
        
        if (dish?.Restaurant is null || dish.RestaurantId != request.RestaurantId)
        {
            throw new DishNotFoundException(request.RestaurantId, request.DishId);
        }
        
        if (!_authorizationService.Authorize(dish.Restaurant))
        {
            throw new ForbiddenException("You are not authorized to delete a dish of this restaurant.");
        }
        
        _dishRepository.Delete(dish);
        await _dishRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Deleted Dish with id = {DishId} from Restaurant with id = {RestaurantId}",
                                request.DishId, 
                                request.RestaurantId);
    }
}