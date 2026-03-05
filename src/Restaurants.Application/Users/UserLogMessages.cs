using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Users;

public static partial class UserLogMessages
{
    [LoggerMessage(
        EventId = 3001, 
        Level = LogLevel.Information, 
        Message = "Assigned user {UserId} to role {RoleName}")]
    
    public static partial void LogRoleAssignmentToUser(this ILogger logger, int userId, string roleName);
    
    [LoggerMessage(
        EventId = 3002, 
        Level = LogLevel.Information, 
        Message = "Removed user {UserId} from role {RoleName}")]
    
    public static partial void LogRoleRemovalFromUser(this ILogger logger, int userId, string roleName);
    
    [LoggerMessage(
        EventId = 3003, 
        Level = LogLevel.Information, 
        Message = "Updated user {UserId}")]
    
    public static partial void LogCurrentUserUpdate(this ILogger logger, int userId);
}