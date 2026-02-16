using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDetailsDto>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetRestaurantByIdQueryHandler> _logger;

    public GetRestaurantByIdQueryHandler(IRepository<Restaurant> restaurantRepository, 
                                         IMapper mapper, 
                                         ILogger<GetRestaurantByIdQueryHandler> logger)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<RestaurantDetailsDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Id);

        var restaurant = await _restaurantRepository.GetByIdAsync(id: request.Id,
                                                                  include: q => q.Include(r => r.Dishes)
                                                                                 .Include(r => r.Category)
                                                                                 .AsSplitQuery(),
                                                                  track: false,
                                                                  cancellationToken: cancellationToken);
        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(request.Id);
        }
        
        _logger.LogInformation("Retrieved Restaurant with id = {Id}", request.Id);

        return _mapper.Map<RestaurantDetailsDto>(restaurant);
    }
}