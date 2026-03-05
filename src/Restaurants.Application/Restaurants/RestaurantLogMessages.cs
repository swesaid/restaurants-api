using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Restaurants;

internal static partial class RestaurantLogMessages
{
    [LoggerMessage(
        EventId = 1001, 
        Level = LogLevel.Information, 
        Message = "Created Restaurant {RestaurantId} for the User {UserId}")]
    
    internal static partial void LogRestaurantCreation(this ILogger logger, int restaurantId, int userId);
    
    [LoggerMessage(
        EventId = 1002, 
        Level = LogLevel.Information, 
        Message = "Deleted Restaurant {RestaurantId}")]
    
    internal static partial void LogRestaurantDeletion(this ILogger logger, int restaurantId);

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Information,
        Message = "Updated Restaurant {RestaurantId}")]

    internal static partial void LogRestaurantUpdate(this ILogger logger, int restaurantId);
}