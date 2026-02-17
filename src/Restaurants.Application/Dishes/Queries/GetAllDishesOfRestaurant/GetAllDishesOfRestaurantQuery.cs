using MediatR;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Dishes.DTO;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQuery : IRequest<PagedResult<DishDto>>
{
    public int RestaurantId { get; set; }
    public QueryParameters Parameters { get; set; }

    public GetAllDishesOfRestaurantQuery(int restaurantId, QueryParameters parameters)
    {
        RestaurantId = restaurantId;
        Parameters = parameters;
    }
}