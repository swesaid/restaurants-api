using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandlerTests
{
    private readonly CreateRestaurantCommandHandler _cut;
    private readonly Mock<IRepository<Restaurant>> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;

    public CreateRestaurantCommandHandlerTests()
    {
        _mockRepository = new Mock<IRepository<Restaurant>>();
        _mockMapper = new Mock<IMapper>();
        var mockLogger = new Mock<ILogger<CreateRestaurantCommandHandler>>();
        
        _cut = new CreateRestaurantCommandHandler(_mockRepository.Object, 
                                                  _mockMapper.Object, 
                                                  mockLogger.Object);
    }

    [Fact]
    
    public async Task Handle_ForValidRequest_CreatesRestaurantAndReturnsId()
    {
        //Arrange
        var request = new CreateRestaurantCommand();
        var restaurant = new Restaurant();
        
        _mockMapper.Setup(m => m.Map<Restaurant>(request))
                   .Returns(restaurant);
        //Act
        var id = await _cut.Handle(request, TestConstants.EmptyToken);
        
        //Assert
        Assert.Equal(restaurant.Id, id);
        _mockRepository.Verify(r => r.AddAsync(restaurant, TestConstants.EmptyToken), Times.Once);
        _mockRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
    
}