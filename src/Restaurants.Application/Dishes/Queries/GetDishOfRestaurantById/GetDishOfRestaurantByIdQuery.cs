using MediatR;
using Restaurants.Application.Dishes.DTO;

namespace Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;

public class GetDishOfRestaurantByIdQuery : IRequest<DishDto>
{ 
    public int RestaurantId { get; set; }
    public int DishId { get; set; }

    public GetDishOfRestaurantByIdQuery(int restaurantId, int dishId)
    {
        RestaurantId = restaurantId;
        DishId = dishId;
    }
}