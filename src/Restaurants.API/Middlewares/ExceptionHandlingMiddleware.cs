using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;

namespace Restaurants.API.Middlewares;

internal class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, 
                                       ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogInformation(ex, "Request was cancelled by the user: {Message}", ex.Message);

            context.Response.StatusCode = 499; 
        }
        
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        (int statusCode, string title) = exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
            ValidationException => (StatusCodes.Status400BadRequest, "Validation Failed"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Input"),
            IdentityException => (StatusCodes.Status400BadRequest, "Identity Error"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
            UnauthenticatedException => (StatusCodes.Status401Unauthorized, "Authentication Required"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error"),
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Server Error: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("Client Error ({StatusCode}): {Message}", statusCode, exception.Message);
        }
        
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;
        
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == StatusCodes.Status500InternalServerError ? "An internal server error occurred." : exception.Message,
        };

        AddErrors(exception, problemDetails);
        
        await JsonSerializer.SerializeAsync(context.Response.Body, problemDetails);
    }

    private static void AddErrors(Exception exception, ProblemDetails problemDetails)
    {
        switch (exception)
        {
            case ValidationException validationException:
                problemDetails.Extensions["errors"] =  validationException.Errors;
                break;
            case IdentityException identityException:
                problemDetails.Extensions["errors"] =  identityException.Errors;
                break;
        }
    }
}