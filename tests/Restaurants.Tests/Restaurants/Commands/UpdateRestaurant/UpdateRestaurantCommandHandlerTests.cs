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
    private readonly Mock<IRepository<Restaurant>> _mockRestaurantRepository;
    private readonly Mock<IMapper> _stubMapper;
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public UpdateRestaurantCommandHandlerTests()
    {
        _mockRestaurantRepository = new Mock<IRepository<Restaurant>>();
        _stubMapper = new Mock<IMapper>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var dummyLogger = new Mock<ILogger<UpdateRestaurantCommandHandler>>();
        
        _cut = new UpdateRestaurantCommandHandler(_mockRestaurantRepository.Object, 
                                                  _stubMapper.Object, 
                                                  dummyLogger.Object, 
                                                  _stubAuthorizationService.Object);
    }

    [Fact]

    public async Task Handle_ForNonExistingRestaurant_ThrowsRestaurantNotFoundException()
    {
        //Arrange
        var command = new UpdateRestaurantCommand { Id = TestConstants.ValidId };
        
        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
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
        
        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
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

    public async Task Handle_ForExistingRestaurantAndAuthorizedUser_UpdatesRestaurant()
    {
        //Arrange
        var command = new UpdateRestaurantCommand { Id = TestConstants.ValidId };
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        
        _mockRestaurantRepository.Setup(r => r.GetByIdAsync(
            TestConstants.ValidId,
            null,
            true,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _stubAuthorizationService.Setup(s => s.AuthorizeAsync(It.IsAny<Restaurant>(), CancellationToken.None))
                                 .ReturnsAsync(true);
        
        _stubMapper.Setup(m => m.Map(command, restaurant))
                   .Returns(restaurant);
        //Act
        await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        _mockRestaurantRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
}