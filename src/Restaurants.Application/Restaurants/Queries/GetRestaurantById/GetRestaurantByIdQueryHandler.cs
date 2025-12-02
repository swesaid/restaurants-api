using AutoMapper;
using MediatR;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IMapper _mapper;

    public GetRestaurantByIdQueryHandler(IRestaurantRepository restaurantRepository, 
                                         IMapper mapper)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        int id = request.Id;
        
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        
        var restaurant = await _restaurantRepository.GetByIdAsync(id);

        if (restaurant is null)
        {
            throw new RestaurantNotFoundException(id);
        }

        return _mapper.Map<RestaurantDto>(restaurant);
    }
}