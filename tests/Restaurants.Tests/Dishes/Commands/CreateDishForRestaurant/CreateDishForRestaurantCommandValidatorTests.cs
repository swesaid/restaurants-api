using Restaurants.Application.Dishes.Commands.CreateDishForRestaurant;

namespace Restaurants.Tests.Dishes.Commands.CreateDishForRestaurant;

public class CreateDishForRestaurantCommandValidatorTests
{
    private readonly CreateDishForRestaurantCommandValidator _cut;

    public CreateDishForRestaurantCommandValidatorTests()
    {
        _cut = new CreateDishForRestaurantCommandValidator();
    }

    [Fact]

    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse()
    {
        //Arrange
        var command = new CreateDishForRestaurantCommand();
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count > 0);
        });
    }

    [Fact]

    public async Task ValidateAsync_ForValidInput_ReturnsTrue()
    {
        //Arrange
        var command = new CreateDishForRestaurantCommand()
        {
            Price = 1,
            Name = "Test",
            RestaurantId = TestConstants.ValidId,
            KiloCalories = 100
        };
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsValid);
            Assert.True(result.Errors.Count == 0);
        });
    }
}