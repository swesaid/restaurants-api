using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantCommandHandlerTests
{
    private readonly DeleteRestaurantCommandHandler _cut;
    private readonly Mock<IRepository<Restaurant>> _mockRepository;
    private readonly Mock<IRestaurantAuthorizationService> _mockAuthorizationService;

    public DeleteRestaurantCommandHandlerTests()
    {
        _mockRepository = new Mock<IRepository<Restaurant>>();
        _mockAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var mockLogger = new Mock<ILogger<DeleteRestaurantCommandHandler>>();
        
        _cut = new DeleteRestaurantCommandHandler(_mockRepository.Object, 
                                                  mockLogger.Object, 
                                                  _mockAuthorizationService.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]

    public async Task Handle_ForNonPositiveId_ThrowsArgumentOutOfRangeException(int restaurantId)
    {
        //Arrange
        var command = new DeleteRestaurantCommand(restaurantId);
        
        //Act, Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]
    
    public async Task Handle_ForNonExistingRestaurant_ThrowsRestaurantNotFoundException()
    {
        //Arrange
        var command = new DeleteRestaurantCommand(TestConstants.ValidId);
        
        _mockRepository.Setup(r => r.GetByIdAsync(
                TestConstants.ValidId,
                null,
                false,
                TestConstants.EmptyToken
        )).ReturnsAsync(default(Restaurant));
        
        //Act, Assert
        await Assert.ThrowsAsync<RestaurantNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]

    public async Task Handle_ForFailedAuthorization_ThrowsForbiddenException()
    {
        //Arrange
        var command = new DeleteRestaurantCommand(TestConstants.ValidId);
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        
        _mockRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
            null,
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _mockAuthorizationService.Setup(s => s.Authorize(It.IsAny<Restaurant>()))
                                 .Returns(false);
        //Act, Assert
        await Assert.ThrowsAsync<ForbiddenException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]

    public async Task Handle_ForExistingRestaurantAndAuthorizedUser_DeletesRestaurant()
    {
        //Arrange
        var command = new DeleteRestaurantCommand(TestConstants.ValidId);
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        
        _mockRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
            null,
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _mockAuthorizationService.Setup(s => s.Authorize(It.IsAny<Restaurant>()))
                                 .Returns(true);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockRepository.Verify(r => r.Delete(restaurant), Times.Once);
        _mockRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}