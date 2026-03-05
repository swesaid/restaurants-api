using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Dishes;

internal static partial class DishLogMessages
{
    [LoggerMessage(
        EventId = 1101, 
        Level = LogLevel.Information, 
        Message = "Created Dish {DishId} for the Restaurant {RestaurantId}")]
    
    internal static partial void LogDishCreation(this ILogger logger, int dishId, int restaurantId);
    
    [LoggerMessage(
        EventId = 1102, 
        Level = LogLevel.Information, 
        Message = "Deleted Dish {DishId} from the Restaurant {RestaurantId}")]
    
    internal static partial void LogDishDeletion(this ILogger logger, int dishId, int restaurantId);
    
    [LoggerMessage(
        EventId = 1103, 
        Level = LogLevel.Information, 
        Message = "Deleted {DishesCount} dishes from the Restaurant {RestaurantId}")]
    
    internal static partial void LogAllDishesDeletion(this ILogger logger, int dishesCount, int restaurantId);
    
    [LoggerMessage(
        EventId = 1104, 
        Level = LogLevel.Information, 
        Message = "Updated Dish {DishId} from the Restaurant {RestaurantId}")]
    
    internal static partial void LogDishUpdate(this ILogger logger, int dishId, int restaurantId);
}