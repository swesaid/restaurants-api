using MediatR;
using Restaurants.Application.Dishes.DTO;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQuery : IRequest<IEnumerable<DishDto>>
{
    public int RestaurantId { get; set; }

    public GetAllDishesOfRestaurantQuery(int restaurantId)
    {
        RestaurantId = restaurantId;
    }
}