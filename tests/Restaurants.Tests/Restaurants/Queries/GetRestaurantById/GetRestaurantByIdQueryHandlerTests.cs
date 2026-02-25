using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandlerTests
{
    private readonly GetRestaurantByIdQueryHandler _cut;
    private readonly Mock<IRepository<Restaurant>> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;

    public GetRestaurantByIdQueryHandlerTests()
    {
        _mockRepository = new Mock<IRepository<Restaurant>>();
        _mockMapper = new Mock<IMapper>();
        var mockLogger = new Mock<ILogger<GetRestaurantByIdQueryHandler>>();

        _cut = new GetRestaurantByIdQueryHandler(_mockRepository.Object,
                                                 _mockMapper.Object,
                                                 mockLogger.Object);
    }

    [Fact]

    public async Task Handle_ForNonPositiveRestaurantId_ThrowsArgumentOutOfRangeException()
    {
        //Arrange
        var query = new GetRestaurantByIdQuery(0);
        
        //Act, Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _cut.Handle(query, TestConstants.EmptyToken));
    }

    [Fact]

    public async Task Handle_ForNonExistingRestaurant_ThrowsRestaurantNotFoundException()
    {
        //Arrange
        var query = new GetRestaurantByIdQuery(TestConstants.ValidId);

        _mockRepository.Setup(r => r.GetByIdAsync(
            query.Id,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(default(Restaurant));
        
        //Act, Assert
        await Assert.ThrowsAsync<RestaurantNotFoundException>(() => _cut.Handle(query, TestConstants.EmptyToken));
    }

    [Fact]

    public async Task Handle_ForExistingRestaurant_ReturnsRestaurantDetailsDto()
    {
        //Arrange
        var query = new GetRestaurantByIdQuery(TestConstants.ValidId);
        var restaurant = new Restaurant() { Id = TestConstants.ValidId };
        var restaurantDetailsDto = new RestaurantDetailsDto() { Id = restaurant.Id };

        _mockRepository.Setup(r => r.GetByIdAsync(
            query.Id,
            It.IsAny<Func<IQueryable<Restaurant>, IQueryable<Restaurant>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(restaurant);
        
        _mockMapper.Setup(m => m.Map<RestaurantDetailsDto>(restaurant))
                   .Returns(restaurantDetailsDto);
        
        //Act
        var result = await _cut.Handle(query, TestConstants.EmptyToken);
        
        Assert.Equivalent(restaurantDetailsDto, result);
    }
}