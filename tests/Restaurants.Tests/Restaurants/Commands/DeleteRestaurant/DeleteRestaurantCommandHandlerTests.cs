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
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public DeleteRestaurantCommandHandlerTests()
    {
        _mockRepository = new Mock<IRepository<Restaurant>>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var mockLogger = new Mock<ILogger<DeleteRestaurantCommandHandler>>();
        
        _cut = new DeleteRestaurantCommandHandler(_mockRepository.Object, 
                                                  mockLogger.Object, 
                                                  _stubAuthorizationService.Object);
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
                command.Id,
                null,
                true,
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
            command.Id,
            null,
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(false);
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
            command.Id,
            null,
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockRepository.Verify(r => r.Delete(restaurant), Times.Once);
        _mockRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}