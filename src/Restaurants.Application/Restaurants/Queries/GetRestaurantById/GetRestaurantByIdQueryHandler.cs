using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDetailsDto>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    
    public GetRestaurantByIdQueryHandler(IRepository<Restaurant> restaurantRepository, 
                                         IMapper mapper)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<RestaurantDetailsDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Id);

        var restaurantDetailsDto = await _restaurantRepository.GetQueryable()
                                                    .ProjectTo<RestaurantDetailsDto>(_mapper.ConfigurationProvider)
                                                    .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (restaurantDetailsDto is null)
        {
            throw new RestaurantNotFoundException(request.Id);
        }
        
        return restaurantDetailsDto;
    }
}