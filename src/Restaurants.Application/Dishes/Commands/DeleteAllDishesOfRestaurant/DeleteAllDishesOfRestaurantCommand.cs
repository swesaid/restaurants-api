using MediatR;

namespace Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;

public class DeleteAllDishesOfRestaurantCommand : IRequest
{
    public int RestaurantId { get; set; }
    
    public DeleteAllDishesOfRestaurantCommand(int restaurantId)
    {
        RestaurantId = restaurantId;
    }
}