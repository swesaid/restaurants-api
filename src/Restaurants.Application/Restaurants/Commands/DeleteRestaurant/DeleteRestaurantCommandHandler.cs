using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ILogger<DeleteRestaurantCommandHandler> _logger;

    public DeleteRestaurantCommandHandler(IRestaurantRepository restaurantRepository, 
                                          ILogger<DeleteRestaurantCommandHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Id);

        bool isDeleted = await _restaurantRepository.DeleteAsync(request.Id, cancellationToken);

        if (!isDeleted)
        {
            throw new RestaurantNotFoundException(request.Id);
        }
        
        _logger.LogInformation("Deleted Restaurant with id = {Id}", request.Id);
        
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
    }
}