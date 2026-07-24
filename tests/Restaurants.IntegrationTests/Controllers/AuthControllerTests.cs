using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Domain.Constants;
using Restaurants.IntegrationTests.Configurations;
using Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.User;

namespace Restaurants.IntegrationTests.Controllers;

public class AuthControllerTests : IntegrationTestBase
{
    private const string RequestUri = "api/auth";

    public AuthControllerTests(CustomApiFactory factory)
        : base(factory)
    {
    }

    [Fact]
    
    public async Task Register_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        var request = new RegisterUserRequestBuilder().WithCountry("NonExistent")
            .WithDateOfBirth(TestConstants.InvalidDateOfBirth)
            .AsOwner()
            .Build();

        var expectedErrors = new Dictionary<string, string[]>
        {
            ["Country"] = new[] { "The selected country is not supported." },
            ["DateOfBirth"] = new[] { $"You must be at least {DomainConstants.UserMinAge} years old to register as an owner." },
        };

        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/register", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });

        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.Deserialize<Dictionary<string, string[]>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }

    [Fact]
    
    public async Task Register_ForUnsuccessfulRegistration_ReturnsBadRequest()
    {
        //Arrange
        var user = new UserBuilder().Build();
        var identityRole = new IdentityRoleBuilder().Build();

        var request = new RegisterUserRequestBuilder().WithEmail(user.Email!)
            .Build();

        await ExecuteIdentityAsync(async (userManager, roleManager) =>
        {
            await roleManager.CreateAsync(identityRole);
            await userManager.CreateAsync(user, request.Password);
            await userManager.AddToRoleAsync(user, Roles.User);
        });

        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/register", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        //Assert
        Assert.NotNull(problemDetails);
        Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());

        Assert.Multiple(() =>
        {
            Assert.Equal("Identity Error", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("Registration failed.", problemDetails.Detail);
        });

        Assert.True(problemDetails.Extensions.ContainsKey("errors"));
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;
        var actualErrors = errorsElement.Deserialize<IReadOnlyList<string>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(actualErrors);
        Assert.Contains(actualErrors, e => e.Contains("already taken", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    
    public async Task Register_ForSuccessfulRegistration_ReturnsOk()
    {
        //Arrange
        var expectedRoles = new Dictionary<string, IdentityRole<int>>()
        {
            [Roles.User] = new IdentityRoleBuilder().Build(),
            [Roles.Owner] = new IdentityRoleBuilder().WithName(Roles.Owner).Build()
        };                                                   
        
        var request = new RegisterUserRequestBuilder().AsOwner().Build();

        await ExecuteRoleManagerAsync(async roleManager =>
        {
            foreach (var identityRole in expectedRoles.Values)
            {
                await roleManager.CreateAsync(identityRole);
            }
        });
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/register", request);
        
        //Assert
        await ExecuteUserManagerAsync(async userManager =>
        {
           var user = await userManager.FindByEmailAsync(request.Email);
           Assert.NotNull(user);
           
           var userRoles = await userManager.GetRolesAsync(user);
           Assert.Equivalent(expectedRoles.Keys, userRoles);
        });
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}