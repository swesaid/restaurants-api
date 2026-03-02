using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurants.API.Models;
using Restaurants.Application.Users.DTO;
using Restaurants.Domain.Constants;
using Restaurants.IntegrationTests.Configurations;
using Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

namespace Restaurants.IntegrationTests.Controllers;

public class UserControllerTests : IntegrationTestBase
{
    private const string RequestUri = "api/users";
    
    public UserControllerTests(CustomApiFactory factory) 
        : base(factory)
    {
    }

    [Fact]

    public async Task AssignUserToRole_ForNonAdminUsers_ReturnsForbidden()
    {
        //Arrange
        var request = new AssignUserToRoleRequest { Role = "Super Admin" };
        
        AuthenticateAsUser(TestConstants.ValidId + 1, Roles.Owner, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/roles", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]

    public async Task AssignUserToRole_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        var request = new AssignUserToRoleRequest { Role = "Super Admin" };
        var expectedErrors = new List<string> {"Invalid role."};
        
        AuthenticateAsUser(TestConstants.ValidId + 1, Roles.Admin, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}/roles", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.EnumerateObject()
            .SelectMany(property => property.Value.EnumerateArray())
            .Select(error => error.GetString()!)
            .ToList();
        
        Assert.Multiple(() =>
        {
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }
    
    [Fact]

    public async Task AssignUserToRole_ForNonExistingUserInDb_ReturnsNotFound()
    {
        //Arrange
        var request = new AssignUserToRoleRequest { Role = Roles.User };
        
        AuthenticateAsUser(TestConstants.ValidId, Roles.Admin, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{TestConstants.ValidId + 1}/roles", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
            Assert.Equal("Not Found", problemDetails.Title);
        });
    }
    
    [Fact]

    public async Task AssignUserToRole_ForValidInput_ReturnsOk()
    {
        //Arrange
        var user = new UserBuilder()
            .WithEmail("user@test.com")
            .Build();
        
        var role = new IdentityRoleBuilder()
            .WithName(Roles.User)
            .Build();

        var request = new AssignUserToRoleRequest { Role = Roles.User };

        await ExecuteDbContextAsync(async db =>
        {
            db.Users.Add(user);
            db.Roles.Add(role);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id + 1, Roles.Admin, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.PostAsJsonAsync($"{RequestUri}/{user.Id}/roles", request);
        var dto = await response.Content.ReadFromJsonAsync<AssignUserToRoleDto>();
        
        //Assert
        Assert.NotNull(dto);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(user.Email, dto.Email);
            Assert.Contains(Roles.User, dto.Roles);
        });
    }
    
    [Fact]

    public async Task DeleteUserFromRole_ForNonAdminUsers_ReturnsForbidden()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId + 1, Roles.Owner, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{TestConstants.ValidId}/roles/{Roles.Owner}");
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]

    public async Task DeleteUserFromRole_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var user = new UserBuilder()
            .WithEmail("user@test.com")
            .Build();
        
        var role = new IdentityRoleBuilder()
            .WithName(Roles.Owner)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Users.Add(user);
            db.Roles.Add(role);
            await db.SaveChangesAsync();

            var userRole = new IdentityUserRole<int> { UserId = user.Id, RoleId = role.Id };
            
            db.UserRoles.Add(userRole);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id + 1, Roles.Admin, TestConstants.ValidDateOfBirth, TestConstants.ValidCountry);

        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{user.Id}/roles/{role.Name}");
        
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        await ExecuteDbContextAsync(async db =>
        {
            var isFound = await db.UserRoles.AnyAsync(x => x.UserId == user.Id && x.RoleId == role.Id);
            Assert.False(isFound);
        });
    }
}