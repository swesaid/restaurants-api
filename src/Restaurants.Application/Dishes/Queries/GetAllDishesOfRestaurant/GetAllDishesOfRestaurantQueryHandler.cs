using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQueryHandler : IRequestHandler<GetAllDishesOfRestaurantQuery, PagedResult<DishDto>>
{
    private readonly IRepository<Dish> _dishRepository;
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    public GetAllDishesOfRestaurantQueryHandler(IRepository<Dish> dishRepository, 
                                                IRepository<Restaurant> restaurantRepository,
                                                IMapper mapper)
    {
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<DishDto>> Handle(GetAllDishesOfRestaurantQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Parameters);
        
        bool restaurantExists = await _restaurantRepository.ExistsAsync(request.RestaurantId, cancellationToken);
        
        if (!restaurantExists)
        {
            throw new RestaurantNotFoundException(request.RestaurantId);
        }

        var baseQuery = _dishRepository.GetQueryable(filter: d => d.RestaurantId == request.RestaurantId, track: false)
                                       .Search(request.Parameters.Search);
        
        int dishesCount = await baseQuery.CountAsync(cancellationToken);
        
        var dishDtos = await baseQuery.Sort(request.Parameters.SortBy, request.Parameters.SortOrder)
                                      .Skip(request.Parameters.PageSize * (request.Parameters.Page - 1))
                                      .Take(request.Parameters.PageSize)
                                      .ProjectTo<DishDto>(_mapper.ConfigurationProvider)
                                      .ToListAsync(cancellationToken);
        
        return new PagedResult<DishDto>(dishDtos, request.Parameters.Page, request.Parameters.PageSize, dishesCount);
    }
}