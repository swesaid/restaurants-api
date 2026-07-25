using System.Text.Json;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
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
    private readonly Mock<IHostEnvironment> _stubEnvironment = new();
    
    public ExceptionHandlingMiddlewareTests()
    {
        _stubEnvironment.Setup(x => x.EnvironmentName)
                        .Returns(Environments.Development);
    }
    
    [Fact]
    
    public async Task InvokeAsync_ForOperationCanceledException_SetsResponseStatusCodeTo499()
    {
        //Arrange
        RequestDelegate next = (_) => throw new OperationCanceledException();
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);
        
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
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);
        
        //Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync<ProblemDetails>(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal(title, problemDetails.Title);
            Assert.Equal(statusCode, problemDetails.Status);
            Assert.Equal(context.Request.Path, problemDetails.Instance);
            Assert.True(problemDetails.Extensions.ContainsKey("traceId"));
        });
    }

    [Fact]

    public async Task InvokeAsync_ForIdentityException_WritesDetailsToResponseBody()
    {
        //Arrange
        string[] errors = ["error1", "error2", "error3"];
        
        RequestDelegate next = (_) => throw new IdentityOperationException("An identity error occurred.", errors);
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["Identity"] = errors
        };
        
        //Act
        await middleware.InvokeAsync(context);
        
        var problemDetails = await GetProblemDetailsAsync<ValidationProblemDetails>(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal("Identity Error", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equivalent(expectedErrors, problemDetails.Errors);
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
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["property1"] = ["error1", "error2"],
            ["property2"] = ["error3", "error4"]
        };
        
        //Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync<ValidationProblemDetails>(context);  
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(TestConstants.JsonProblemContentType, context.Response.ContentType);
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equivalent(expectedErrors, problemDetails.Errors);
        });
    }
    
    [Fact]
    
    public async Task InvokeAsync_InProduction_MasksUnhandledExceptionDetailsAndOmitsStackTrace()
    {
        // Arrange
        _stubEnvironment.Setup(x => x.EnvironmentName)
                        .Returns(Environments.Production);
        
        RequestDelegate next = (_) => throw new Exception("Database Connection Failed!");
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);

        // Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync<ProblemDetails>(context);

        // Assert
        Assert.Equal("An internal server error occurred.", problemDetails.Detail);
        Assert.False(problemDetails.Extensions.ContainsKey("stackTrace"));
    }

    [Fact]
    
    public async Task InvokeAsync_InDevelopment_ExposesUnhandledExceptionDetailsAndStackTrace()
    {
        // Arrange
        const string exceptionMessage = "Database Connection Failed!";
        RequestDelegate next = (_) => throw new Exception("Database Connection Failed!");
        var context = CreateDefaultHttpContext();
        var middleware = new ExceptionHandlingMiddleware(next, _dummyLogger.Object, _stubEnvironment.Object);

        // Act
        await middleware.InvokeAsync(context);
        var problemDetails = await GetProblemDetailsAsync<ProblemDetails>(context);

        // Assert
        Assert.Equal(exceptionMessage, problemDetails.Detail);
        Assert.True(problemDetails.Extensions.ContainsKey("stackTrace"));
    }
    
    public static TheoryData<Exception, string, int> ExceptionsData()
    {
        return new TheoryData<Exception, string, int>
        {
            { new EntityNotFoundException("Entity not found"), "Not Found", StatusCodes.Status404NotFound },
            { new ArgumentException("Validation error"), "Invalid Input", StatusCodes.Status400BadRequest },
            { new ForbiddenException("Access forbidden"), "Forbidden", StatusCodes.Status403Forbidden },
            { new UnauthenticatedException("User is not authenticated"), "Authentication Required", StatusCodes.Status401Unauthorized },
            { new Exception("Some exception occured"), "Internal Server Error", StatusCodes.Status500InternalServerError }
        };
    }
    
    private static HttpContext CreateDefaultHttpContext()
    {
        return new DefaultHttpContext
        {
            Request = {Path = "/api/test-endpoint"},
            Response = { Body = new MemoryStream() },
            TraceIdentifier = "test-trace-id-123"
        };
    }

    private static async Task<T> GetProblemDetailsAsync<T>(HttpContext context) where T : ProblemDetails
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var reader = new StreamReader(context.Response.Body);
        var responseBody = await reader.ReadToEndAsync();
        
        return JsonSerializer.Deserialize<T>(responseBody, new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true 
        })!;
    }
}