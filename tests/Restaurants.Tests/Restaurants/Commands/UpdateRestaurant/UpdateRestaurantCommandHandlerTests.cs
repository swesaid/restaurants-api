using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandHandlerTests
{
    private readonly UpdateRestaurantCommandHandler _cut;
    private readonly Mock<IRepository<Restaurant>> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<IRestaurantAuthorizationService> _mockAuthorizationService;

    public UpdateRestaurantCommandHandlerTests()
    {
        _mockRepository = new Mock<IRepository<Restaurant>>();
        _mockMapper = new Mock<IMapper>();
        _mockAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var mockLogger = new Mock<ILogger<UpdateRestaurantCommandHandler>>();
        
        _cut = new UpdateRestaurantCommandHandler(_mockRepository.Object, 
                                                  _mockMapper.Object, 
                                                  mockLogger.Object, 
                                                  _mockAuthorizationService.Object);
    }

    [Fact]

    public async Task Handle_ForNonExistingRestaurant_ThrowsRestaurantNotFoundException()
    {
        //Arrange
        var command = new UpdateRestaurantCommand { Id = TestConstants.ValidId };
        
        _mockRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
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
        var command = new UpdateRestaurantCommand { Id = TestConstants.ValidId };
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        
        _mockRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
            null,
            true,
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

    public async Task Handle_ForExistingRestaurantAndAuthorizedUser_UpdatesRestaurant()
    {
        //Arrange
        var command = new UpdateRestaurantCommand { Id = TestConstants.ValidId };
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        
        _mockRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
            null,
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _mockAuthorizationService.Setup(s => s.Authorize(It.IsAny<Restaurant>()))
                                 .Returns(true);
        
        _mockMapper.Setup(m => m.Map(command, restaurant))
                   .Returns(restaurant);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockRepository.Verify(r => r.Update(restaurant), Times.Once);
        _mockRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}