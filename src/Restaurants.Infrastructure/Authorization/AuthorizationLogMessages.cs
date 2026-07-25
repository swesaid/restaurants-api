using Microsoft.Extensions.Logging;

namespace Restaurants.Infrastructure.Authorization;

internal static partial class AuthorizationLogMessages
{
    //Authorization Service log messages
    
    [LoggerMessage(
        EventId = 4101, 
        Level = LogLevel.Debug, 
        Message = "[{ServiceType}] Authorizing User {UserId} for access to Restaurant {RestaurantId}")]
    
    internal static partial void LogAuthorizationAttempt(this ILogger logger, string serviceType, int userId, int restaurantId);
    
    [LoggerMessage(
        EventId = 4102,
        Level = LogLevel.Debug, 
        Message = "[{ServiceType}] Authorizing User {UserId} to create a Restaurant")]
    
    internal static partial void LogAuthorizationAttempt(this ILogger logger, string serviceType, int userId);
    
    [LoggerMessage(
        EventId = 4103, 
        Level = LogLevel.Warning, 
        Message = "Failed {ServiceType} service. User is not authenticated or missing claim.")]
    
    internal static partial void LogAuthorizationFailure(this ILogger logger, string serviceType);
    
    [LoggerMessage(
        EventId = 4104, 
        Level = LogLevel.Information, 
        Message = "Failed {ServiceType} service. User {UserId} is not authorized to modify/delete the Restaurant {RestaurantId} (Missing ownership or legal age)")]
    
    internal static partial void LogAuthorizationFailure(this ILogger logger, string serviceType, int userId, int restaurantId);
    
    [LoggerMessage(
        EventId = 4105, 
        Level = LogLevel.Information, 
        Message = "Failed {ServiceType} service. User {UserId} is not authorized to create a Restaurant (Missing owner role or legal age)")]
    
    internal static partial void LogAuthorizationCreateFailure(this ILogger logger, string serviceType, int userId);
}