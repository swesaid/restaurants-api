using MediatR;

namespace Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;

public class DeleteDishOfRestaurantCommand : IRequest
{
    public int RestaurantId { get; set; }
    public int DishId { get; set; }
    
    public DeleteDishOfRestaurantCommand(int restaurantId, int dishId)
    {
        RestaurantId = restaurantId;
        DishId = dishId;
    }
}