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
    private readonly Mock<IUserContext>  _stubUserContext;

    public RestaurantAuthorizationServiceTests()
    {
        _stubUserContext = new Mock<IUserContext>();
        var dummyLogger = new Mock<ILogger<RestaurantAuthorizationService>>();
        
        _sut = new RestaurantAuthorizationService(_stubUserContext.Object, dummyLogger.Object);
    }

    [Fact]

    public void Authorize_ForNotAuthenticatedUser_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(false);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public void Authorize_ForMissingUserIdClaim_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns((int?)null);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.False(result);
    }

    [Fact]

    public void Authorize_ForUserWhoIsNotTheOwnerOfRestaurantOrAdmin_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId + 1);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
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
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(true);
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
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
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(true);
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId + 1);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(true);
        //Act
        var result = _sut.Authorize(restaurant);
        
        //Assert
        Assert.True(result);
    }
}