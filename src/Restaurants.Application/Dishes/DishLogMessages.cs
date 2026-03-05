using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Dishes;

public static partial class DishLogMessages
{
    [LoggerMessage(
        EventId = 2001, 
        Level = LogLevel.Information, 
        Message = "Created Dish {DishId} for the Restaurant {RestaurantId}")]
    
    public static partial void LogDishCreation(this ILogger logger, int dishId, int restaurantId);
    
    [LoggerMessage(
        EventId = 2002, 
        Level = LogLevel.Information, 
        Message = "Deleted Dish {DishId} from the Restaurant {RestaurantId}")]
    
    public static partial void LogDishDeletion(this ILogger logger, int dishId, int restaurantId);
    
    [LoggerMessage(
        EventId = 2003, 
        Level = LogLevel.Information, 
        Message = "Deleted {DishesCount} dishes from the Restaurant {RestaurantId}")]
    
    public static partial void LogAllDishesDeletion(this ILogger logger, int dishesCount, int restaurantId);
    
    [LoggerMessage(
        EventId = 2004, 
        Level = LogLevel.Information, 
        Message = "Updated Dish {DishId} from the Restaurant {RestaurantId}")]
    
    public static partial void LogDishUpdate(this ILogger logger, int dishId, int restaurantId);
}