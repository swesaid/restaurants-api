using AutoMapper;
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
        int id = request.Id;
        
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        bool isDeleted = await _restaurantRepository.DeleteAsync(id);

        if (!isDeleted)
        {
            throw new RestaurantNotFoundException(id);
        }
        
        _logger.LogInformation("Successfully deleted Restaurant with id = {Id}", id);
        
        await _restaurantRepository.SaveChangesAsync();
    }
}