using System.Net;
using System.Net.Http.Json;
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
        var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        //Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, problemDetails.Errors);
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
        var problemDetails = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        //Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Identity Error", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.True(problemDetails.Errors.ContainsKey("Identity"));
            Assert.NotEmpty(problemDetails.Errors["Identity"]);
        });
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