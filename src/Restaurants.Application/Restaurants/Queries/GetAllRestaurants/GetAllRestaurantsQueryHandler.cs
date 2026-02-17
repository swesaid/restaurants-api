using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Extensions;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, PagedResult<RestaurantDto>>
{
    private readonly IRepository<Restaurant> _restaurantRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<GetAllRestaurantsQuery> _validator;

    public GetAllRestaurantsQueryHandler(IRepository<Restaurant> restaurantRepository, 
                                         IMapper mapper, 
                                         IValidator<GetAllRestaurantsQuery> validator)
    {
        _restaurantRepository = restaurantRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<PagedResult<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var baseQuery = _restaurantRepository.GetQueryable(track: false)
                                             .Filter(request.Parameters)
                                             .Search(request.Parameters.Search);
        
        int totalCount = await baseQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / request.Parameters.PageSize);
        
        var sortedQuery = baseQuery.Sort(request.Parameters.SortBy, request.Parameters.SortOrder);
                                                
        var restaurants =  await sortedQuery.Skip(request.Parameters.PageSize * (request.Parameters.Page - 1))
                                            .Take(request.Parameters.PageSize)
                                            .ProjectTo<RestaurantDto>(_mapper.ConfigurationProvider)
                                            .ToListAsync(cancellationToken);
        
        return new PagedResult<RestaurantDto>(restaurants, request.Parameters.Page, request.Parameters.PageSize, totalPages, totalCount);
    }
}