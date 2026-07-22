using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Authorization.Services;

namespace Restaurants.Tests.Authorization.Services;

public class RestaurantAuthorizationServiceTests
{
    private readonly RestaurantAuthorizationService _sut;
    private readonly Mock<IUserContext>  _stubUserContext;
    private readonly Mock<IUserRepository> _stubUserRepository;

    public RestaurantAuthorizationServiceTests()
    {
        _stubUserContext = new Mock<IUserContext>();
        _stubUserRepository = new Mock<IUserRepository>();
        var dummyLogger = new Mock<ILogger<RestaurantAuthorizationService>>();
        
        _sut = new RestaurantAuthorizationService(_stubUserContext.Object, dummyLogger.Object, _stubUserRepository.Object);
    }

    [Fact]

    public async Task Authorize_ForNotAuthenticatedUser_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(false);
        //Act
        var result = await _sut.AuthorizeAsync(restaurant, CancellationToken.None);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public async Task Authorize_ForMissingUserIdClaim_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns((int?)null);
        //Act
        var result = await _sut.AuthorizeAsync(restaurant, CancellationToken.None);
        
        //Assert
        Assert.False(result);
    }

    [Fact]

    public async Task Authorize_ForUserWhoIsNotTheOwnerOfRestaurantOrAdmin_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId + 1);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(false);
        //Act
        var result = await _sut.AuthorizeAsync(restaurant, CancellationToken.None);
        
        //Assert
        Assert.False(result);
    }

    [Fact]

    public async Task Authorize_ForOwnerNotAtLegalAge_ReturnsFalse()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        DateOnly invalidDateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-17));
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(true);
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(false);
        
        _stubUserContext.Setup(x => x.IsInRole(Roles.Owner))
                        .Returns(true);
        
        _stubUserRepository.Setup(x => x.GetDateOfBirthAsync(restaurant.OwnerId, CancellationToken.None))
                           .ReturnsAsync(invalidDateOfBirth);
        
        //Act
        var result = await _sut.AuthorizeAsync(restaurant);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public async Task Authorize_ForOwnerAtLegalAge_ReturnsTrue()
    {
        //Arrange
        var restaurant = new Restaurant {OwnerId = TestConstants.ValidId};
        DateOnly validDateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-18));
        
        _stubUserContext.Setup(x => x.IsAuthenticated)
                        .Returns(true);
        
        _stubUserContext.Setup(x => x.UserId)
                        .Returns(restaurant.OwnerId);

        _stubUserContext.Setup(x => x.IsInRole(Roles.Admin))
                        .Returns(false);
        
        _stubUserContext.Setup(x => x.IsInRole(Roles.Owner))
                        .Returns(true);
        
        _stubUserRepository.Setup(x => x.GetDateOfBirthAsync(restaurant.OwnerId, CancellationToken.None))
                           .ReturnsAsync(validDateOfBirth);
        
        //Act
        var result = await _sut.AuthorizeAsync(restaurant);
        
        //Assert
        Assert.True(result);
    }
    
    [Fact]

    public async Task Authorize_ForAdmin_ReturnsTrue()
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
        var result = await _sut.AuthorizeAsync(restaurant);
        
        //Assert
        Assert.True(result);
    }
}