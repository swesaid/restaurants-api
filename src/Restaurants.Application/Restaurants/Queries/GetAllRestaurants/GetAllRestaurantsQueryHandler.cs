using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;

    public GetAllRestaurantsQueryHandler(IRepository<Restaurant> restaurantRepository, 
                                         IMapper mapper)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var restaurants = _restaurantRepository.GetQueryable(track: false);
        
        return await _mapper.ProjectTo<RestaurantDto>(restaurants)
                            .ToListAsync(cancellationToken);
    }
}