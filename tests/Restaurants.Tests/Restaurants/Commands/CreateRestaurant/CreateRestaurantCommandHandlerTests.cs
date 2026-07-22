using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions.Security;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandHandlerTests
{
    private readonly CreateRestaurantCommandHandler _cut;
    private readonly Mock<IRepository<Restaurant>> _mockRestaurantRepository;
    private readonly Mock<IMapper> _stubMapper;
    private readonly Mock<IRestaurantAuthorizationService> _stubAuthorizationService;

    public CreateRestaurantCommandHandlerTests()
    {
        _mockRestaurantRepository = new Mock<IRepository<Restaurant>>();
        _stubMapper = new Mock<IMapper>();
        _stubAuthorizationService = new Mock<IRestaurantAuthorizationService>();
        var dummyLogger = new Mock<ILogger<CreateRestaurantCommandHandler>>();
        
        _cut = new CreateRestaurantCommandHandler(_mockRestaurantRepository.Object, 
                                                  _stubMapper.Object, 
                                                  dummyLogger.Object,
                                                  _stubAuthorizationService.Object);
    }

    [Fact]
    
    public async Task Handle_ForFailedAuthorization_ThrowsForbiddenException()
    {
        //Arrange
        var command = new CreateRestaurantCommand();
        
        _stubAuthorizationService.Setup(s => s.AuthorizeCreateAsync(CancellationToken.None))
                                 .ReturnsAsync(false);
        //Act, Assert
        await Assert.ThrowsAsync<ForbiddenException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]
    
    public async Task Handle_ForValidRequest_CreatesRestaurantAndReturnsId()
    {
        //Arrange
        var request = new CreateRestaurantCommand();
        var restaurant = new Restaurant(){Id = TestConstants.ValidId};
        
        _stubAuthorizationService.Setup(s => s.AuthorizeCreateAsync(CancellationToken.None))
                                 .ReturnsAsync(true);
        
        _stubMapper.Setup(m => m.Map<Restaurant>(request))
                   .Returns(restaurant);
        //Act
        var id = await _cut.Handle(request, TestConstants.EmptyToken);
        
        //Assert
        Assert.Equal(restaurant.Id, id);
        
        _mockRestaurantRepository.Verify(r => r.AddAsync(restaurant, TestConstants.EmptyToken), Times.Once);
        _mockRestaurantRepository.Verify(r => r.SaveChangesAsync(TestConstants.EmptyToken), Times.Once);
    }
    
}