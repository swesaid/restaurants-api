using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Dishes.Commands.DeleteAllDishesOfRestaurant;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Dishes.Commands.DeleteAllDishesOfRestaurant;

public class DeleteAllDishesOfRestaurantCommandHandlerTests
{
    private readonly DeleteAllDishesOfRestaurantCommandHandler _cut;
    private readonly Mock<IDishRepository> _mockDishRepository;
    private readonly Mock<IRepository<Restaurant>> _stubRestaurantRepository;
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public DeleteAllDishesOfRestaurantCommandHandlerTests()
    {
        _mockDishRepository = new Mock<IDishRepository>();
        _stubRestaurantRepository = new Mock<IRepository<Restaurant>>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var dummyLogger = new Mock<ILogger<DeleteAllDishesOfRestaurantCommandHandler>>();
        
        _cut = new DeleteAllDishesOfRestaurantCommandHandler(_mockDishRepository.Object, 
                                                             _stubRestaurantRepository.Object, 
                                                             dummyLogger.Object, 
                                                             _stubAuthorizationService.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]

    public async Task Handle_ForNonPositiveRestaurantId_ThrowsArgumentOutOfRangeException(int restaurantId)
    {
        //Arrange
        var command = new DeleteAllDishesOfRestaurantCommand(restaurantId);
        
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
        var command = new DeleteAllDishesOfRestaurantCommand(TestConstants.ValidId);

        _stubRestaurantRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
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
        var command = new DeleteAllDishesOfRestaurantCommand(TestConstants.ValidId);
        var restaurant = new Restaurant { Id = command.RestaurantId };

        _stubRestaurantRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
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
    
    public async Task Handle_ForExistingRestaurantAndAuthorizedUser_DeletesAllDishesOfRestaurant()
    {
        //Arrange
        var command = new DeleteAllDishesOfRestaurantCommand(TestConstants.ValidId);
        var restaurant = new Restaurant { Id = command.RestaurantId };

        _stubRestaurantRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);

        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockDishRepository.Verify(r => r.DeleteAllForRestaurantAsync(command.RestaurantId, TestConstants.EmptyToken), Times.Once);
    }
}