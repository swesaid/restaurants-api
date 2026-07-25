using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;

namespace Restaurants.API.Middlewares;

internal class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(RequestDelegate next, 
                                       ILogger<ExceptionHandlingMiddleware> logger, 
                                       IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogCancelledRequest(ex, context.Request.Method, context.Request.Path);
            context.Response.StatusCode = 499; 
        }
        
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var metadata = MapExceptionMetadata(exception);
        
        if (metadata.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogServerError(exception, context.Request.Method, context.Request.Path, metadata.StatusCode);
        }
        else
        {
            _logger.LogClientError(context.Request.Method, context.Request.Path, metadata.StatusCode, exception.Message);
        }
        
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = metadata.StatusCode;

        var problemDetails = CreateProblemDetails(context, exception, metadata, _environment.IsDevelopment());
        
        await JsonSerializer.SerializeAsync(context.Response.Body, problemDetails, problemDetails.GetType());
    }

    private static ExceptionMetadata MapExceptionMetadata(Exception exception)
    {
        return exception switch
        {
            EntityNotFoundException => new(StatusCodes.Status404NotFound, "Not Found", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4"),
            ValidationException => new(StatusCodes.Status400BadRequest, "Validation Failed", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1"),
            ArgumentException => new(StatusCodes.Status400BadRequest, "Invalid Input", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1"),
            IdentityException => new(StatusCodes.Status400BadRequest, "Identity Error", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1"),
            ForbiddenException => new(StatusCodes.Status403Forbidden, "Forbidden", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.3"),
            UnauthenticatedException => new(StatusCodes.Status401Unauthorized, "Authentication Required", "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1"),
            _ => new(StatusCodes.Status500InternalServerError, "Internal Server Error", "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"),
        };
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, Exception exception, ExceptionMetadata metadata, bool isDevelopment)
    {
        ProblemDetails problemDetails = exception switch
        {
            ValidationException validationEx => new ValidationProblemDetails(validationEx.Errors),
            IdentityException identityEx => new ValidationProblemDetails(new Dictionary<string, string[]> 
            { 
                { "Identity", identityEx.Errors!.ToArray() } 
            }),
            _ => new ProblemDetails()
        };

        problemDetails.Status = metadata.StatusCode;
        problemDetails.Title = metadata.Title;
        problemDetails.Type = metadata.Type;
        
        problemDetails.Instance = context.Request.Path;
        problemDetails.Detail = metadata.StatusCode == StatusCodes.Status500InternalServerError && !isDevelopment
            ? "An internal server error occurred." 
            : exception.Message;

        if (!string.IsNullOrWhiteSpace(context.TraceIdentifier))
        {
            problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        }

        if (isDevelopment)
        {
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
        }

        return problemDetails;
    }
}