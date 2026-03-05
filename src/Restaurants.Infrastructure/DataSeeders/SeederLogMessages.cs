using Microsoft.Extensions.Logging;

namespace Restaurants.Infrastructure.DataSeeders;

internal static partial class SeederLogMessages
{
    [LoggerMessage(
        EventId = 4001, 
        Level = LogLevel.Error, 
        Message = "Seeding aborted. Database connection failed.")]
    
    internal static partial void LogSeedingAbort(this ILogger logger);
    
    [LoggerMessage(
        EventId = 4002, 
        Level = LogLevel.Information, 
        Message = "Seeding database with initial data...")]
    
    internal static partial void LogSeedingStart(this ILogger logger);

    [LoggerMessage(
        EventId = 4003, 
        Level = LogLevel.Information, 
        Message = "Database seeding completed.")]
    
    internal static partial void LogSeedingCompletion(this ILogger logger);

    [LoggerMessage(
        EventId = 4004,
        Level = LogLevel.Information,
        Message = "Seeding Roles...")]

    internal static partial void LogRolesSeeding(this ILogger logger);
    
    [LoggerMessage(
        EventId = 4005,
        Level = LogLevel.Information,
        Message = "Seeding Users and adding them to roles...")]

    internal static partial void LogUsersWithRolesSeeding(this ILogger logger);
    
    [LoggerMessage(
        EventId = 4006,
        Level = LogLevel.Error,
        Message = "Failed to seed user {Email}. Errors: {Errors}")]

    internal static partial void LogUserSeedingFailure(this ILogger logger, string email, string errors);
    
    [LoggerMessage(
        EventId = 4007,
        Level = LogLevel.Information,
        Message = "Seeding Categories...")]

    internal static partial void LogCategoriesSeeding(this ILogger logger);
    
    [LoggerMessage(
        EventId = 4008,
        Level = LogLevel.Information,
        Message = "Seeding Restaurants...")]

    internal static partial void LogRestaurantsSeeding(this ILogger logger);
}