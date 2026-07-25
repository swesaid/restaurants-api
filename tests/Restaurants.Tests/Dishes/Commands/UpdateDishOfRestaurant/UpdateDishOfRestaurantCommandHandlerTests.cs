using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Dishes.Commands.UpdateDishOfRestaurant;

public class UpdateDishOfRestaurantCommandHandlerTests
{
    private readonly UpdateDishOfRestaurantCommandHandler _cut;
    private readonly Mock<IDishRepository> _mockDishRepository;
    private readonly Mock<IMapper> _stubMapper;
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public UpdateDishOfRestaurantCommandHandlerTests()
    {
        _mockDishRepository = new Mock<IDishRepository>();
        _stubMapper = new Mock<IMapper>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var dummyLogger = new Mock<ILogger<UpdateDishOfRestaurantCommandHandler>>();
        
        _cut = new UpdateDishOfRestaurantCommandHandler(_mockDishRepository.Object, 
                                                        _stubMapper.Object, 
                                                        dummyLogger.Object, 
                                                        _stubAuthorizationService.Object);
    }
    
    [Fact]

    public async Task Handle_ForNonExistingDish_ThrowsDishNotFoundException()
    {
        //Arrange
        var command = new UpdateDishOfRestaurantCommand
        {
            Id = TestConstants.ValidId, 
            RestaurantId = TestConstants.ValidId
        };
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            true,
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
        var command = new UpdateDishOfRestaurantCommand
        {
            Id = TestConstants.ValidId, 
            RestaurantId = TestConstants.ValidId
        };
        
        var dish = new Dish
        {
            RestaurantId = command.RestaurantId + 1, 
            Restaurant = new Restaurant()
        };
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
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
        var command = new UpdateDishOfRestaurantCommand
        {
            Id = TestConstants.ValidId, 
            RestaurantId = TestConstants.ValidId
        };
        
        var dish = new Dish
        {
            RestaurantId = command.RestaurantId, 
            Restaurant = new Restaurant()
        };
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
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
    
    public async Task Handle_ForExistingDishAndAuthorizedUser_UpdatesDishOfRestaurant()
    {
        //Arrange
        var command = new UpdateDishOfRestaurantCommand
        {
            Id = TestConstants.ValidId, 
            RestaurantId = TestConstants.ValidId
        };
        
        var dish = new Dish
        {
            RestaurantId = command.RestaurantId, 
            Restaurant = new Restaurant()
        };
        
        _mockDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        
        _stubMapper.Setup(m => m.Map(command, dish))
                   .Returns(dish);
        
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockDishRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}