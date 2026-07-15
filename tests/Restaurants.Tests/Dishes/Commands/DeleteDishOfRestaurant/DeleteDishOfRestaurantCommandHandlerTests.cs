using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Dishes.Commands.DeleteDishOfRestaurant;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Dishes.Commands.DeleteDishOfRestaurant;

public class DeleteDishOfRestaurantCommandHandlerTests
{
    private readonly DeleteDishOfRestaurantCommandHandler _cut;
    private readonly Mock<IDishRepository> _mockDishRepository;
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public DeleteDishOfRestaurantCommandHandlerTests()
    {
        _mockDishRepository = new Mock<IDishRepository>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var dummyLogger = new Mock<ILogger<DeleteDishOfRestaurantCommandHandler>>();
        
        _cut = new DeleteDishOfRestaurantCommandHandler(_mockDishRepository.Object, 
                                                        dummyLogger.Object, 
                                                        _stubAuthorizationService.Object);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]

    public async Task Handle_ForNonPositiveRestaurantAndOrDishId_ThrowsArgumentOutOfRangeException(int restaurantId, int dishId)
    {
        //Arrange
        var command = new DeleteDishOfRestaurantCommand(restaurantId, dishId);
        
        //Act, Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]

    public async Task Handle_ForNonExistingDish_ThrowsDishNotFoundException()
    {
        //Arrange
        var command = new DeleteDishOfRestaurantCommand(TestConstants.ValidId, TestConstants.ValidId);
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.DishId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(default(Dish));
        
        //Act, Assert
        await Assert.ThrowsAsync<DishNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]

    public async Task Handle_ForADishFromOtherRestaurant_ThrowsDishNotFoundException()
    {
        //Arrange
        var command = new DeleteDishOfRestaurantCommand(TestConstants.ValidId, TestConstants.ValidId);
        var dish = new Dish {Id = command.DishId, RestaurantId = command.RestaurantId + 1, Restaurant = new Restaurant()};
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.DishId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);
        
        //Act, Assert
        await Assert.ThrowsAsync<DishNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]
    
    public async Task Handle_ForFailedAuthorization_ThrowsForbiddenException()
    {
        //Arrange
        var command = new DeleteDishOfRestaurantCommand(TestConstants.ValidId, TestConstants.ValidId);
        var dish = new Dish {Id = command.DishId, RestaurantId = command.RestaurantId, Restaurant = new Restaurant()};
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.DishId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(false);
        //Act, Assert
        await Assert.ThrowsAsync<ForbiddenException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]
    
    public async Task Handle_ForValidDishInRestaurant_DeletesIt()
    {
        //Arrange
        var command = new DeleteDishOfRestaurantCommand(TestConstants.ValidId, TestConstants.ValidId);
        var dish = new Dish {Id = command.DishId, RestaurantId = command.RestaurantId, Restaurant = new Restaurant()};
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.DishId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockDishRepository.Verify(r => r.Delete(dish), Times.Once);
        _mockDishRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}