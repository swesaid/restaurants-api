using MediatR;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQuery : IRequest<PagedResult<RestaurantDto>>
{
    public RestaurantQueryParameters Parameters { get; set; }

    public GetAllRestaurantsQuery(RestaurantQueryParameters parameters)
    {
        Parameters = parameters;
    }
}