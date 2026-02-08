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
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;

    public GetDishOfRestaurantByIdQueryHandler(ILogger<GetDishOfRestaurantByIdQueryHandler> logger, 
                                               IDishRepository dishRepository, 
                                               IMapper mapper)
    {
        _logger = logger;
        _dishRepository = dishRepository;
        _mapper = mapper;
    }

    public async Task<DishDto> Handle(GetDishOfRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.RestaurantId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.DishId);
        
        var dish = await _dishRepository.GetByIdAsync(id: request.DishId, 
                                                      track: false,
                                                      cancellationToken: cancellationToken);
        
        if (dish is null || dish.RestaurantId != request.RestaurantId)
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