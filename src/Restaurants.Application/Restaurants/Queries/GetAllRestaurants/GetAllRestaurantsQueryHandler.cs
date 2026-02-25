using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Extensions;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, PagedResult<RestaurantDto>>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    
    public GetAllRestaurantsQueryHandler(IRepository<Restaurant> restaurantRepository, 
                                         IMapper mapper)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var baseQuery = _restaurantRepository.GetQueryable(track: false)
                                             .Filter(request.Parameters)
                                             .Search(request.Parameters.Search);
        
        int restaurantsCount = await baseQuery.CountAsync(cancellationToken);
        
        var restaurantDtos =  await baseQuery.Sort(request.Parameters.SortBy, request.Parameters.SortOrder)
                                             .Skip(request.Parameters.PageSize * (request.Parameters.Page - 1))
                                             .Take(request.Parameters.PageSize)
                                             .ProjectTo<RestaurantDto>(_mapper.ConfigurationProvider)
                                             .ToListAsync(cancellationToken);
        
        return new PagedResult<RestaurantDto>(restaurantDtos, request.Parameters.Page, request.Parameters.PageSize, restaurantsCount);
    }
}