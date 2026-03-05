using Microsoft.Extensions.Logging;

namespace Restaurants.Infrastructure.Authorization;

internal static partial class AuthorizationLogMessages
{
    //Age Range Requirement log messages
    
    [LoggerMessage(
        EventId = 4101, 
        Level = LogLevel.Warning, 
        Message = "Failed authorization requirement {RequirementName}. DateOfBirth and/or UserId claims are missing.")]
    
    internal static partial void LogAuthorizationRequirementFailure(this ILogger logger, string requirementName);
    
    [LoggerMessage(
        EventId = 4102, 
        Level = LogLevel.Warning, 
        Message = "User {UserId} failed authorization requirement {RequirementName}")]
    
    internal static partial void LogAuthorizationRequirementFailure(this ILogger logger, int userId, string requirementName);
    
    [LoggerMessage(
        EventId = 4103, 
        Level = LogLevel.Information, 
        Message = "User {UserId} passed authorization requirement {RequirementName}")]
    
    internal static partial void LogAuthorizationRequirementSuccess(this ILogger logger, int userId, string requirementName);
    
    //Authorization Service log messages
    
    [LoggerMessage(
        EventId = 4104, 
        Level = LogLevel.Debug, 
        Message = "[{ServiceType}] Authorizing User {UserId} for access to Restaurant {RestaurantId}")]
    
    internal static partial void LogAuthorizationAttempt(this ILogger logger, string serviceType, int userId, int restaurantId);
    
    [LoggerMessage(
        EventId = 4105, 
        Level = LogLevel.Warning, 
        Message = "Failed {ServiceType} service. User is not authenticated or missing claim.")]
    
    internal static partial void LogAuthorizationServiceFailure(this ILogger logger, string serviceType);
    
    [LoggerMessage(
        EventId = 4106, 
        Level = LogLevel.Information, 
        Message = "Failed {ServiceType} service. User {UserId} is not the owner of Restaurant {RestaurantId}")]
    
    internal static partial void LogAuthorizationServiceFailure(this ILogger logger, string serviceType, int userId, int restaurantId);
}