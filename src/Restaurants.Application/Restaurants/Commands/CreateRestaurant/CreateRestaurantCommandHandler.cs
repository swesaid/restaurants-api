using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;
    
    public CreateRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                          IMapper mapper, 
                                          ILogger<CreateRestaurantCommandHandler> logger, 
                                          IRestaurantAuthorizationService authorizationService)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _logger = logger;
        _authorizationService = authorizationService;
    }

    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        if (!await _authorizationService.AuthorizeCreateAsync(cancellationToken))
        {
            throw new ForbiddenException("You are not authorized to create a restaurant.");
        }
        
        var restaurant = _mapper.Map<Restaurant>(request);
        
        await _restaurantRepository.AddAsync(restaurant, cancellationToken);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogRestaurantCreation(restaurant.Id, restaurant.OwnerId);
        
        return restaurant.Id;
    }
}