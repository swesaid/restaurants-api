using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Restaurants.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        
        _logger.LogInformation("Processing request {RequestName}", requestName);
        
        var timer = Stopwatch.StartNew();
        
        var response = await next(cancellationToken);
        
        timer.Stop();

        if (timer.ElapsedMilliseconds > ApplicationConstants.SlowRequestThresholdMs)
        {
            _logger.LogWarning("SLOW REQUEST: {Name} took {Time} ms", requestName, timer.ElapsedMilliseconds);
        }
        
        _logger.LogInformation("Completed request {RequestName} in {Time} ms", requestName, timer.ElapsedMilliseconds);
        
        return response;
    }
}