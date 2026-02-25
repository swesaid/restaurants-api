using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateRestaurantCommandHandler> _logger;
    private readonly IRestaurantAuthorizationService _authorizationService;

    public UpdateRestaurantCommandHandler(IRepository<Restaurant> restaurantRepository, 
                                          IMapper mapper, 
                                          ILogger<UpdateRestaurantCommandHandler> logger, 
                                          IRestaurantAuthorizationService authorizationService)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _logger = logger;
        _authorizationService = authorizationService;
    }
    
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {  
        ArgumentNullException.ThrowIfNull(request);
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.Id, 
                                                                  track: true, 
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.Id);
        }

        if (!_authorizationService.Authorize(restaurant))
        {
            throw new ForbiddenException("You are not authorized to update this restaurant.");
        }
        
        _mapper.Map(request, restaurant);
        
        _restaurantRepository.Update(restaurant);
        
        await _restaurantRepository.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Updated Restaurant with id = {Id}", request.Id);
    }
}