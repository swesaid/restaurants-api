using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;

public class GetDishOfRestaurantByIdQueryHandler : IRequestHandler<GetDishOfRestaurantByIdQuery, DishDto>
{
    private readonly ILogger<GetDishOfRestaurantByIdQueryHandler> _logger;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;

    public GetDishOfRestaurantByIdQueryHandler(ILogger<GetDishOfRestaurantByIdQueryHandler> logger, 
                                               IRestaurantRepository restaurantRepository,
                                               IDishRepository dishRepository, 
                                               IMapper mapper)
    {
        _logger = logger;
        _restaurantRepository = restaurantRepository;
        _dishRepository = dishRepository;
        _mapper = mapper;
    }

    public async Task<DishDto> Handle(GetDishOfRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.DishId);
        
        if (!await _restaurantRepository.ExistsAsync(request.RestaurantId))
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }
        
        var dish = await _dishRepository.GetByIdsAsync(request.RestaurantId, request.DishId);

        if (dish is null)
        {
            throw new DishNotFoundException(request.RestaurantId, request.DishId);
        }
        
        var dishDto = _mapper.Map<DishDto>(dish);
        
        _logger.LogInformation("Retrieved a dish with id = {DishId} and restaurant id = {RestaurantId}", 
                                dish.Id, 
                                request.RestaurantId);
        
        return dishDto;
    }
}