using Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

namespace Restaurants.Tests.Dishes.Commands.UpdateDishOfRestaurant;

public class UpdateDishOfRestaurantCommandValidatorTests
{
    private readonly UpdateDishOfRestaurantCommandValidator _cut;

    public UpdateDishOfRestaurantCommandValidatorTests()
    {
        _cut = new UpdateDishOfRestaurantCommandValidator();
    }

    [Fact]

    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse()
    {
        //Arrange
        var command = new UpdateDishOfRestaurantCommand();
        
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
        var command = new UpdateDishOfRestaurantCommand()
        {
            Id = TestConstants.ValidId,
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