namespace Restaurants.API.Logging;

public static partial class MiddlewareLogMessages
{
    [LoggerMessage(
        EventId = 8001, 
        Level = LogLevel.Error, 
        Message = "A server error occurred resulting in a {StatusCode} response.")]
    public static partial void LogServerError(this ILogger logger, Exception exception, int statusCode);

    [LoggerMessage(
        EventId = 8002, 
        Level = LogLevel.Warning, 
        Message = "A client error occurred resulting in a {StatusCode} response.")]
    public static partial void LogClientError(this ILogger logger, Exception exception, int statusCode);
    
    [LoggerMessage(
        EventId = 8003, 
        Level = LogLevel.Information, 
        Message = "Request was cancelled by the user.")]
    public static partial void LogCancelledRequest(this ILogger logger, Exception exception);
}