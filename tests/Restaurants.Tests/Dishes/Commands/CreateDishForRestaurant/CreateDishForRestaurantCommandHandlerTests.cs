using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;
using Restaurants.Application.Restaurants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Dishes.Commands.CreateDishForRestaurant;

public class CreateDishForRestaurantCommandHandlerTests
{
    private readonly CreateDishForRestaurantCommandHandler _cut;
    private readonly Mock<IDishRepository> _mockDishRepository;
    private readonly Mock<IRepository<Restaurant>> _mockRestaurantRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<IRestaurantAuthorizationService> _mockAuthorizationService;

    public CreateDishForRestaurantCommandHandlerTests()
    {
        _mockDishRepository = new Mock<IDishRepository>();
        _mockRestaurantRepository = new Mock<IRepository<Restaurant>>();
        _mockMapper = new Mock<IMapper>();
        _mockAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var mockLogger = new Mock<ILogger<CreateDishForRestaurantCommandHandler>>();

        _cut = new CreateDishForRestaurantCommandHandler(_mockRestaurantRepository.Object,
                                                         _mockDishRepository.Object,
                                                         _mockMapper.Object,
                                                         mockLogger.Object,
                                                         _mockAuthorizationService.Object);
    }

    [Fact]
    
    public async Task Handle_ForNonExistingRestaurant_ThrowsRestaurantNotFoundException()
    {
        //Arrange
        var command = new CreateDishForRestaurantCommand { RestaurantId = TestConstants.ValidId };

        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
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
        var command = new CreateDishForRestaurantCommand { RestaurantId = TestConstants.ValidId };
        var restaurant = new Restaurant { Id = command.RestaurantId };

        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);

        _mockAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(false);

        //Act, Assert
        await Assert.ThrowsAsync<ForbiddenException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]
    
    public async Task Handle_ForExistingRestaurantAndAuthorizedUser_CreatesDishAndReturnsId()
    {
        //Arrange
        var command = new CreateDishForRestaurantCommand { RestaurantId = TestConstants.ValidId };
        var restaurant = new Restaurant { Id = command.RestaurantId };
        var dish = new Dish() { RestaurantId = command.RestaurantId };

        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);

        _mockAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        
        _mockMapper.Setup(m => m.Map<Dish>(command))
                   .Returns(dish);
        
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockDishRepository.Verify(r => r.AddAsync(dish, TestConstants.EmptyToken), Times.Once);
        _mockDishRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}