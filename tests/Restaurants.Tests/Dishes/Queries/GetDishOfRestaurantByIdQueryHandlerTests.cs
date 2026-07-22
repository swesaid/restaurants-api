using AutoMapper;
using Moq;
using Restaurants.Application.Dishes.DTO;
using Restaurants.Application.Dishes.Queries.GetDishOfRestaurantById;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Dishes.Queries;

public class GetDishOfRestaurantByIdQueryHandlerTests
{
    private readonly GetDishOfRestaurantByIdQueryHandler _cut;
    private readonly Mock<IDishRepository> _stubDishRepository;
    private readonly Mock<IMapper> _stubMapper;

    public GetDishOfRestaurantByIdQueryHandlerTests()
    {
        _stubDishRepository = new Mock<IDishRepository>();
        _stubMapper = new Mock<IMapper>();
        
        _cut = new GetDishOfRestaurantByIdQueryHandler(_stubDishRepository.Object, 
                                                       _stubMapper.Object);
    }
    
    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]

    public async Task Handle_ForNonPositiveRestaurantAndOrDishId_ThrowsArgumentOutOfRangeException(int restaurantId, int dishId)
    {
        //Arrange
        var command = new GetDishOfRestaurantByIdQuery(restaurantId, dishId);
        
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
        var command = new GetDishOfRestaurantByIdQuery(TestConstants.ValidId, TestConstants.ValidId);
        
        _stubDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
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
        var command = new GetDishOfRestaurantByIdQuery(TestConstants.ValidId, TestConstants.ValidId);
        var dish = new Dish { RestaurantId = command.RestaurantId + 1, Restaurant = new Restaurant()};
        
        _stubDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);
        
        //Act, Assert
        await Assert.ThrowsAsync<DishNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]

    public async Task Handle_ForExistingDishAndAuthorizedUser_ReturnsDishDto()
    {
        //Arrange
        var command = new GetDishOfRestaurantByIdQuery(TestConstants.ValidId, TestConstants.ValidId);
        var dish = new Dish 
        { 
            RestaurantId = command.RestaurantId, 
            Restaurant = new Restaurant()
        };

        var dishDto = new DishDto { Id = dish.Id };
        
        _stubDishRepository.Setup(r => r.GetByIdAsync(
            command.RestaurantId,
            It.IsAny<Func<IQueryable<Dish>, IQueryable<Dish>>>(),
            false,
            TestConstants.EmptyToken
        )).ReturnsAsync(dish);

        _stubMapper.Setup(m => m.Map<DishDto>(dish))
                   .Returns(dishDto);
        
        //Act
        var result = await _cut.Handle(command, TestConstants.EmptyToken);

        Assert.Equivalent(dishDto, result);
    }
}