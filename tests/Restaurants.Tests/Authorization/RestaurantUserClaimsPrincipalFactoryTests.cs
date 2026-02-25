using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Authorization;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.Tests.Authorization;

public class RestaurantUserClaimsPrincipalFactoryTests
{
    [Fact]

    public async Task CreateAsync_ForUserWithCountryAndDateOfBirthClaims_AddsClaims()
    {
        //Arrange
        var stubUserManager = GetMockUserManager();
        var dummyRoleManager = GetMockRoleManager();
        var stubOptions = new Mock<IOptions<IdentityOptions>>();
        
        stubOptions.Setup(x => x.Value)
                   .Returns(new IdentityOptions());

        var user = new User
        {
            Id = 1,
            Email = "test@test.com",
            UserName = "test",
            Country = "TestCountry",
            DateOfBirth = new DateOnly(2000, 1, 1),
        };
        
        stubUserManager.Setup(x => x.GetUserIdAsync(user)).ReturnsAsync(user.Id.ToString());
        stubUserManager.Setup(x => x.GetUserNameAsync(user)).ReturnsAsync(user.UserName);
        stubUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string>());
        stubUserManager.Setup(x => x.GetClaimsAsync(user)).ReturnsAsync(new List<Claim>());
        
        var factory = new RestaurantUserClaimsPrincipalFactory(stubUserManager.Object, 
                                                               dummyRoleManager.Object, 
                                                               stubOptions.Object);
        //Act
        var claimsPrincipal = await factory.CreateAsync(user);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.Contains(claimsPrincipal.Claims, claim => claim.Type == AppClaimTypes.Country && 
                                                             claim.Value == user.Country);
            
            Assert.Contains(claimsPrincipal.Claims, claim => claim.Type == AppClaimTypes.DateOfBirth && 
                                                             claim.Value == user.DateOfBirth.Value.ToString(AppClaimTypes.DateOfBirthFormat));
        });
    }
    
    private static Mock<UserManager<User>> GetMockUserManager()
    {
        var storeMock = new Mock<IUserStore<User>>();
        
        return new Mock<UserManager<User>>(
            storeMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<RoleManager<IdentityRole<int>>> GetMockRoleManager()
    {
        var storeMock = new Mock<IRoleStore<IdentityRole<int>>>();

        return new Mock<RoleManager<IdentityRole<int>>>(
            storeMock.Object, null!, null!, null!, null!);
    }
}