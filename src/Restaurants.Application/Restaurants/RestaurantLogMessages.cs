using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Restaurants;

public static partial class RestaurantLogMessages
{
    [LoggerMessage(
        EventId = 1001, 
        Level = LogLevel.Information, 
        Message = "Created Restaurant {RestaurantId} for the User {UserId}")]
    
    public static partial void LogRestaurantCreation(this ILogger logger, int restaurantId, int userId);
    
    [LoggerMessage(
        EventId = 1002, 
        Level = LogLevel.Information, 
        Message = "Deleted Restaurant {RestaurantId}")]
    
    public static partial void LogRestaurantDeletion(this ILogger logger, int restaurantId);

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Information,
        Message = "Updated Restaurant {RestaurantId}")]

    public static partial void LogRestaurantUpdate(this ILogger logger, int restaurantId);
}