using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQueryHandler : IRequestHandler<GetAllDishesOfRestaurantQuery, IEnumerable<DishDto>>
{
    private readonly ILogger<GetAllDishesOfRestaurantQueryHandler> _logger;
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;

    public GetAllDishesOfRestaurantQueryHandler(ILogger<GetAllDishesOfRestaurantQueryHandler> logger, 
                                                IRepository<Restaurant> restaurantRepository, 
                                                IMapper mapper)
    {
        _logger = logger;
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DishDto>> Handle(GetAllDishesOfRestaurantQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.RestaurantId, 
                                                                  track: false, 
                                                                  include: q => q.Include(r => r.Dishes),
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }
        
        var dishDtos = _mapper.Map<IEnumerable<DishDto>>(restaurant.Dishes);
        
        _logger.LogInformation("Retrieved all dishes for the restaurant with id = {Id}", request.RestaurantId);
        
        return dishDtos;
    }
}