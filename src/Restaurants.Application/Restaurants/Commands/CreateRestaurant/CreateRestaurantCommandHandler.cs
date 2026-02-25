using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateRestaurantCommandHandler> _logger;
    
    public CreateRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                          IMapper mapper, 
                                          ILogger<CreateRestaurantCommandHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var restaurant = _mapper.Map<Restaurant>(request);
        
        await _restaurantRepository.AddAsync(restaurant, cancellationToken);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Created Restaurant with id = {Id} for User with id = {UserId}", 
                                restaurant.Id, 
                                restaurant.OwnerId);
        
        return restaurant.Id;
    }
}