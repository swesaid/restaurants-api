using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Behaviors;

internal static partial class LoggingBehaviorLogMessages
{
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Warning, 
        Message = "SLOW REQUEST: {RequestName} took {ElapsedMilliseconds} ms")]
    
    internal static partial void LogSlowRequest(this ILogger logger, string requestName, long elapsedMilliseconds);
}