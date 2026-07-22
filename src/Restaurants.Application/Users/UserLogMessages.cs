using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Users;

internal static partial class UserLogMessages
{
    [LoggerMessage(
        EventId = 1201, 
        Level = LogLevel.Information, 
        Message = "Assigned user {UserId} to role {RoleName}")]
    
    internal static partial void LogRoleAssignmentToUser(this ILogger logger, int userId, string roleName);
    
    [LoggerMessage(
        EventId = 1202, 
        Level = LogLevel.Information, 
        Message = "Removed user {UserId} from role {RoleName}")]
    
    internal static partial void LogRoleRemovalFromUser(this ILogger logger, int userId, string roleName);
    
    [LoggerMessage(
        EventId = 1203, 
        Level = LogLevel.Information, 
        Message = "Updated user {UserId}")]
    
    internal static partial void LogCurrentUserUpdate(this ILogger logger, int userId);
    
    [LoggerMessage(
        EventId = 1204, 
        Level = LogLevel.Information, 
        Message = "User {UserId} registered successfully with Email {Email}. IsOwner: {IsOwner}")]
    
    internal static partial void LogUserRegistrationSuccess(this ILogger logger, int userId, string email, bool isOwner);
}