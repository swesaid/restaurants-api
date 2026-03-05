using AutoMapper;
using MediatR;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;

public class GetDishOfRestaurantByIdQueryHandler : IRequestHandler<GetDishOfRestaurantByIdQuery, DishDto>
{
    private readonly IDishRepository _dishRepository;
    private readonly IMapper _mapper;

    public GetDishOfRestaurantByIdQueryHandler(IDishRepository dishRepository, 
                                               IMapper mapper)
    {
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
        
        return dishDto;
    }
}