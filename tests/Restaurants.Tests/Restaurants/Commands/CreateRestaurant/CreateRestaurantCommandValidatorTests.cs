using Moq;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandValidatorTests
{
    private readonly CreateRestaurantCommandValidator _cut;
    private readonly Mock<IRepository<Category>> _stubCategoryRepository;

    public CreateRestaurantCommandValidatorTests()
    {
        _stubCategoryRepository = new Mock<IRepository<Category>>();
        _cut = new CreateRestaurantCommandValidator(_stubCategoryRepository.Object);
    }

    [Fact]

    public async Task ValidateAsync_ForValidInput_ReturnsTrue()
    {
        //Arrange
        var command = new CreateRestaurantCommand()
        {
            Name = "True",
            CategoryId = TestConstants.ValidId,
        };
        
        _stubCategoryRepository.Setup(r => r.ExistsAsync(It.IsAny<int>(), TestConstants.EmptyToken))
                               .ReturnsAsync(true);
        //Act
        var result = await _cut.ValidateAsync(command, TestConstants.EmptyToken);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsValid);
            Assert.True(result.Errors.Count == 0);
        });
    }

    [Fact]
    
    public async Task ValidateAsync_ForValidInputAndNonExistentCategory_ReturnsFalse()
    {
        //Arrange
        var command = new CreateRestaurantCommand()
        {
            Name = "True",
            CategoryId = TestConstants.ValidId,
        };
        
        _stubCategoryRepository.Setup(r => r.ExistsAsync(command.CategoryId, TestConstants.EmptyToken))
                               .ReturnsAsync(false);
        //Act
        var result = await _cut.ValidateAsync(command, TestConstants.EmptyToken);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count == 1);
            Assert.Contains(result.Errors, x => x.PropertyName == "CategoryId");
        });
    }

    [Fact]

    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse()
    {
        //Arrange
        var command = new CreateRestaurantCommand();
        
        _stubCategoryRepository.Setup(r => r.ExistsAsync(It.IsAny<int>(), TestConstants.EmptyToken))
                               .ReturnsAsync(It.IsAny<bool>());
        
        //Act
        var result = await _cut.ValidateAsync(command, TestConstants.EmptyToken);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.False(result.IsValid);
            Assert.True(result.Errors.Count > 0);
        });
    }
}