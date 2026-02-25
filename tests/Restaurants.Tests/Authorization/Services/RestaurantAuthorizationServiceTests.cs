using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Authorization.Services;

namespace Restaurants.Tests.Authorization.Services;

public class RestaurantAuthorizationServiceTests
{
    private readonly RestaurantAuthorizationService _sut;
    private readonly Mock<IUserContext>  _mockUserContext;

    public RestaurantAuthorizationServiceTests()
    {
        _mockUserContext = new Mock<IUserContext>();
        var dummyLogger = new Mock<ILogger<RestaurantAuthorizationService>>();
        
        _sut = new RestaurantAuthorizationService(_mockUserContext.Object, dummyLogger.Object);
    }

    [Fact]

    public void Authorize_ForUserWhoIsNotTheOwnerOfRestaurantOrAdmin_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _mockUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId + 1);

        _mockUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(false);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public void Authorize_ForRestaurantOwner_ReturnsTrue()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _mockUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId);

        _mockUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(false);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.True(result);
    }
    
    [Fact]

    public void Authorize_ForAdmin_ReturnsTrue()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _mockUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId + 1);

        _mockUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(true);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.True(result);
    }
}