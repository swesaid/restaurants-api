using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Domain.Constants;
using Restaurants.IntegrationTests.Configurations;
using Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

namespace Restaurants.IntegrationTests.Controllers;

public class IdentityControllerTests : IntegrationTestBase
{
    private const string RequestUri = "api/identity";
    
    public IdentityControllerTests(CustomApiFactory factory) 
        : base(factory)
    {
    }

    [Fact]

    public async Task UpdateMyDetails_ForNotAuthenticatedUser_ReturnsUnauthorized()
    {
        //Arrange
        var request = new UpdateCurrentUserRequestBuilder().Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/me", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]

    public async Task UpdateMyDetails_ForNonExistingUser_ReturnsNotFound()
    {
        //Arrange
        var request = new UpdateCurrentUserRequestBuilder().Build();
        
        AuthenticateAsUser(TestConstants.ValidId, Roles.User, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/me", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
            Assert.Equal("Not Found", problemDetails.Title);
        });
    }

    [Fact]

    public async Task UpdateMyDetails_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        var request = new UpdateCurrentUserRequestBuilder()
            .WithDateOfBirth(TestConstants.InvalidDateOfBirth)
            .WithCountry("Test Country")
            .Build();
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["DateOfBirth"] = new[] { $"You must be at least {DomainConstants.UserMinAge} years old and not older than {DomainConstants.UserMaxAge}." },
            ["Country"] = new[] { $"The country you provided is not valid." },
        };
        
        AuthenticateAsUser(TestConstants.ValidId, Roles.User, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/me", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.NotNull(problemDetails);
        
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.Deserialize<Dictionary<string, string[]>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        
        Assert.Multiple(() =>
        {
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }

    [Fact]

    public async Task UpdateMyDetails_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var request = new UpdateCurrentUserRequestBuilder()
            .WithDateOfBirth(TestConstants.ValidDateOfBirth)
            .WithCountry(TestConstants.ValidCountry)
            .Build();
        
        var user = new UserBuilder().Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.User, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/me", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        await ExecuteDbContextAsync(async db =>
        {
            var updatedUser = await db.Users.FindAsync(user.Id);
    
            Assert.Multiple(() =>
            {
                Assert.NotNull(updatedUser);
                Assert.Equal(request.DateOfBirth, updatedUser.DateOfBirth);
                Assert.Equal(request.Country, updatedUser.Country); 
            });
        });
    }
}