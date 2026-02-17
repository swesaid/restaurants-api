using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQueryHandler : IRequestHandler<GetAllDishesOfRestaurantQuery, PagedResult<DishDto>>
{
    private readonly ILogger<GetAllDishesOfRestaurantQueryHandler> _logger;
    private readonly IRepository<Dish> _dishRepository;
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<GetAllDishesOfRestaurantQuery> _validator;

    public GetAllDishesOfRestaurantQueryHandler(ILogger<GetAllDishesOfRestaurantQueryHandler> logger, 
                                                IRepository<Dish> dishRepository, 
                                                IRepository<Restaurant> restaurantRepository,
                                                IMapper mapper, 
                                                IValidator<GetAllDishesOfRestaurantQuery> validator)
    {
        _logger = logger;
        _dishRepository = dishRepository;
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<PagedResult<DishDto>> Handle(GetAllDishesOfRestaurantQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Parameters);
        
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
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
        
        _logger.LogInformation("Retrieved all dishes for the restaurant with id = {Id}", request.RestaurantId);
        
        return new PagedResult<DishDto>(dishDtos, request.Parameters.Page, request.Parameters.PageSize, dishesCount);
    }
}