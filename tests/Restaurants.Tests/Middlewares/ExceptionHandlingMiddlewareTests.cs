using System.Text.Json;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.API.Middlewares;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Tests.Middlewares;

public class ExceptionHandlingMiddlewareTests
{
    private readonly Mock<ILogger<ExceptionHandlingMiddleware>> _dummyLogger = new();
    
    [Fact]
    
    public async Task InvokeAsync_ForOperationCanceledException_SetsResponseStatusCodeTo499()
    {
        //Arrange
        RequestDelegate next = (_) => throw new OperationCanceledException();
        
        var context = new DefaultHttpContext
        {
            Response = {Body = new MemoryStream()}
        };
        
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object);
        const int expectedStatusCode = 499;
        
        //Act
        await middleware.InvokeAsync(context);
        
        //Assert
        Assert.Equal(expectedStatusCode, context.Response.StatusCode);
    }
    
    
    [Theory]
    [MemberData(nameof(ExceptionsData))]
    
    public async Task InvokeAsync_ForExceptions_WritesDetailsToResponseBody(Exception exception, string title, int statusCode)
    {
        //Arrange
        RequestDelegate next = (_) => throw exception;
        
        var context = new DefaultHttpContext
        {
            Response = {Body = new MemoryStream()}
        };

        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object);
        
        //Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal(title, problemDetails.Title);
            Assert.Equal(statusCode, problemDetails.Status);
        });
    }

    [Fact]

    public async Task InvokeAsync_ForIdentityException_WritesDetailsToResponseBody()
    {
        //Arrange
        IReadOnlyList<string> errors = ["error1", "error2", "error3"];
        
        RequestDelegate next = (_) => throw new IdentityOperationException("An identity error occurred.", errors);
        
        var context = new DefaultHttpContext
        {
            Response = {Body = new MemoryStream()}
        };

        const string expectedTitle = "Identity Error";
        
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object);
        
        //Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal(expectedTitle, problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equivalent(errors, problemDetails.Extensions["errors"]);
        });
    }
    
    [Fact]

    public async Task InvokeAsync_ForValidationException_WritesDetailsToResponseBody()
    {
        //Arrange
        IEnumerable<ValidationFailure> failures =
        [
            new("property1", "error1"),
            new("property1", "error2"),
            new("property2", "error3"),
            new("property2", "error4")
        ];
            
        RequestDelegate next = (_) => throw new ValidationException(failures);
        
        var context = new DefaultHttpContext
        {
            Response = {Body = new MemoryStream()}
        };

        const string expectedTitle = "Validation Failed";
        
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object);
        
        //Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal(expectedTitle, problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equivalent(failures, problemDetails.Extensions["errors"]);
        });
    }
    
    public static TheoryData<Exception, string, int> ExceptionsData()
    {
        var data = new TheoryData<Exception, string, int>
        {
            { new EntityNotFoundException("Entity not found"), "Not Found", StatusCodes.Status404NotFound },
            { new ArgumentException("Validation error"), "Invalid Input", StatusCodes.Status400BadRequest },
            { new ForbiddenException("Access forbidden"), "Forbidden", StatusCodes.Status403Forbidden },
            { new UnauthenticatedException("User is not authenticated"), "Authentication Required", StatusCodes.Status401Unauthorized },
            { new Exception("Some exception occured"), "Internal Server Error", StatusCodes.Status500InternalServerError }
        };
        return data;
    }

    private static async Task<ProblemDetails> GetProblemDetailsAsync(HttpContext context)
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var reader = new StreamReader(context.Response.Body);
        var responseBody = await reader.ReadToEndAsync();
        
        return JsonSerializer.Deserialize<ProblemDetails>(responseBody)!;
    }
}