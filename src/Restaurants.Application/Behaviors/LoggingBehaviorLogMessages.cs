using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Behaviors;

public static partial class LoggingBehaviorMessages
{
    [LoggerMessage(
        EventId = 9001, 
        Level = LogLevel.Warning, 
        Message = "SLOW REQUEST: {RequestName} took {ElapsedMilliseconds} ms")]
    
    public static partial void LogSlowRequest(this ILogger logger, string requestName, long elapsedMilliseconds);
}